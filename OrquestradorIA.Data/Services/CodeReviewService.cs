using System;
using System.IO;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;
using OrquestradorIA.Data.Repositories;

namespace OrquestradorIA.Data.Services;

public class CodeReviewService : ICodeReviewService
{
    private readonly ILLMApiClient _llmClient;
    private readonly IFileSystemService _fileSystem;
    private readonly IChatHistoryRepository _chatHistoryRepository;

    public CodeReviewService(
        ILLMApiClient llmClient, 
        IFileSystemService fileSystem,
        IChatHistoryRepository chatHistoryRepository)
    {
        _llmClient = llmClient;
        _fileSystem = fileSystem;
        _chatHistoryRepository = chatHistoryRepository;
    }

    public async Task<string> ReviewCodeAgainstSpecAsync(string projetoId, string codeFilePath, string specFilePath)
    {
        var codeContent = await _fileSystem.ReadTextAsync(codeFilePath);
        var specContent = await _fileSystem.ReadTextAsync(specFilePath);

        if (string.IsNullOrWhiteSpace(codeContent) || string.IsNullOrWhiteSpace(specContent))
        {
            return "Erro: Arquivo de código ou de especificação não encontrados ou vazios.";
        }

        var systemPrompt = @"Você é um Arquiteto e Revisor de Código Sênior. Sua tarefa é garantir que o desenvolvedor seguiu a especificação e manteve os padrões de Clean Architecture e SOLID. Leia a Especificação a seguir e compare com o Código Implementado. Aponte divergências, falhas de acoplamento ou falta de cumprimento dos critérios de aceite. Seja direto. Termine com o veredito: [APROVADO] ou [REPROVADO].";

        var userPrompt = $@"# Especificação
{specContent}

# Código Implementado ({Path.GetFileName(codeFilePath)})
```csharp
{codeContent}
```";

        var llmResult = await _llmClient.GenerateTextAsync(systemPrompt, userPrompt, requireJsonFormat: false);

        var auditChat = new ChatHistory
        {
            ProjetoId = projetoId,
            Role = "system_qa",
            Conteudo = $"**Auditoria:** {Path.GetFileName(codeFilePath)} vs {Path.GetFileName(specFilePath)}\n\n{llmResult.TextoResposta}",
            TempoExecucaoMs = llmResult.TempoExecucaoMs,
            PromptTokens = llmResult.PromptTokens,
            CompletionTokens = llmResult.CompletionTokens,
            TotalTokens = llmResult.TotalTokens
        };

        await _chatHistoryRepository.InserirAsync(auditChat);

        return llmResult.TextoResposta;
    }
}
