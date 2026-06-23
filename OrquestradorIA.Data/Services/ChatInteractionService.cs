using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using OrquestradorIA.Data.Configuration;
using OrquestradorIA.Data.Domain;
using OrquestradorIA.Data.Repositories;

namespace OrquestradorIA.Data.Services;

public class ChatInteractionService : IChatInteractionService
{
    private readonly ILLMApiClient _llmClient;
    private readonly IChatHistoryRepository _chatHistoryRepository;
    private readonly IFileSystemService _fileSystem;
    private readonly ChatModeSettings _settings;

    public ChatInteractionService(
        ILLMApiClient llmClient, 
        IChatHistoryRepository chatHistoryRepository, 
        IFileSystemService fileSystem, 
        IOptions<ChatModeSettings> options)
    {
        _llmClient = llmClient;
        _chatHistoryRepository = chatHistoryRepository;
        _fileSystem = fileSystem;
        _settings = options.Value;
    }

    public async Task<string> SendProjectMessageAsync(string projetoId, string userMessage, string? currentSpecPathFocus = null)
    {
        // 1. Gravar a userMessage no SQLite via IChatHistoryRepository (Role: "user")
        var userChat = new ChatHistory
        {
            ProjetoId = projetoId,
            Role = "user",
            Conteudo = userMessage
        };
        await _chatHistoryRepository.InserirAsync(userChat);

        // 2. Buscar o histórico do projeto no Dapper. Pegar APENAS as últimas N mensagens
        var historyFull = await _chatHistoryRepository.ObterPorProjetoAsync(projetoId);
        var recentHistory = historyFull.TakeLast(_settings.MaxHistoryMessagesToKeep).ToList();

        // 3. Se currentSpecPathFocus não for nulo, ler o arquivo .md do disco
        string specContext = string.Empty;
        if (!string.IsNullOrEmpty(currentSpecPathFocus))
        {
            var specContent = await _fileSystem.ReadTextAsync(currentSpecPathFocus);
            if (!string.IsNullOrEmpty(specContent))
            {
                specContext = $"\n# Spec Atual em Foco:\n{specContent}\n";
            }
        }

        // 4. Montar o Prompt unindo: SystemConsultantPrompt + Opcional(Conteúdo da Spec atual) + Histórico formatado
        var systemPromptBuilder = new StringBuilder();
        systemPromptBuilder.AppendLine(_settings.SystemConsultantPrompt);
        
        if (!string.IsNullOrEmpty(specContext))
        {
            systemPromptBuilder.AppendLine(specContext);
        }

        systemPromptBuilder.AppendLine("\n# Histórico Recente de Conversa:");
        foreach (var msg in recentHistory)
        {
            // Evitar duplicar a última mensagem do usuário no histórico que será injetado no system prompt,
            // pois a current message já é enviada como "userPrompt" para o LLM.
            if (msg.Id != userChat.Id) 
            {
                systemPromptBuilder.AppendLine($"[{msg.Role}]: {msg.Conteudo}");
            }
        }

        // 5. Chamar a IA
        var systemPrompt = systemPromptBuilder.ToString();
        var llmResult = await _llmClient.GenerateTextAsync(systemPrompt, userMessage, requireJsonFormat: false);

        // 6. Gravar a resposta da IA no SQLite (Role: "assistant") e as métricas
        var assistantChat = new ChatHistory
        {
            ProjetoId = projetoId,
            Role = "assistant",
            Conteudo = llmResult.TextoResposta,
            TempoExecucaoMs = llmResult.TempoExecucaoMs,
            PromptTokens = llmResult.PromptTokens,
            CompletionTokens = llmResult.CompletionTokens,
            TotalTokens = llmResult.TotalTokens
        };
        await _chatHistoryRepository.InserirAsync(assistantChat);

        // 7. Retornar a resposta para a tela
        return llmResult.TextoResposta;
    }
}
