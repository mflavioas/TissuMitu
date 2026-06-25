using System;
using System.Collections.Generic;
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
    private readonly IPromptTemplateService _promptTemplateService;

    private const string DefaultCodeReviewPrompt = @"Você é um Arquiteto e Revisor de Código Sênior. Sua tarefa é garantir que o desenvolvedor seguiu a especificação e manteve os padrões de Clean Architecture e SOLID. Leia a Especificação a seguir e compare com o Código Implementado. Aponte divergências, falhas de acoplamento ou falta de cumprimento dos critérios de aceite. Seja direto. Termine com o veredito: [APROVADO] ou [REPROVADO].

# Especificação
{{SpecContent}}

# Código Implementado ({{FileName}})
```csharp
{{CodeContent}}
```";

    public CodeReviewService(
        ILLMApiClient llmClient, 
        IFileSystemService fileSystem,
        IChatHistoryRepository chatHistoryRepository,
        IPromptTemplateService promptTemplateService)
    {
        _llmClient = llmClient;
        _fileSystem = fileSystem;
        _chatHistoryRepository = chatHistoryRepository;
        _promptTemplateService = promptTemplateService;
    }

    public async Task<string> ReviewCodeAgainstSpecAsync(string projetoId, string codeFilePath, string specFilePath)
    {
        var codeContent = await _fileSystem.ReadTextAsync(codeFilePath);
        var specContent = await _fileSystem.ReadTextAsync(specFilePath);

        if (string.IsNullOrWhiteSpace(codeContent) || string.IsNullOrWhiteSpace(specContent))
        {
            return "Erro: Arquivo de código ou de especificação não encontrados ou vazios.";
        }

        var parameters = new Dictionary<string, string>
        {
            { "SpecContent", specContent },
            { "CodeContent", codeContent },
            { "FileName", Path.GetFileName(codeFilePath) }
        };

        var systemPrompt = await _promptTemplateService.BuildPromptAsync("CodeReviewPrompt.md", parameters, DefaultCodeReviewPrompt);

        // O LLM agora receberá toda a instrução no System Prompt (ou enviamos vazio no user prompt)
        var llmResult = await _llmClient.GenerateTextAsync(systemPrompt, "Analise o código conforme as instruções do sistema.", requireJsonFormat: false);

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
