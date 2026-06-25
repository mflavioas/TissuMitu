using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using OrquestradorIA.Data.Configuration;

namespace OrquestradorIA.Data.Services;

public class SpecFactoryService : ISpecFactoryService
{
    private readonly ILLMApiClient _llmClient;
    private readonly IFileSystemService _fileSystem;
    private readonly ISettingsManagerService _settingsManager;
    private readonly IPromptTemplateService _promptTemplateService;

    private const string DefaultSpecFactoryPrompt = @"Você é um Desenvolvedor Sênior responsável por criar a especificação técnica detalhada.
Com base na Intenção do Usuário e no Contexto do Projeto, gere a Spec correspondente a ESTE Manifesto específico.

# Contexto do Projeto
{{ProjectContext}}

# Manifesto Aprovado
{{ManifestoContent}}";

    public SpecFactoryService(ILLMApiClient llmClient, IFileSystemService fileSystem, ISettingsManagerService settingsManager, IPromptTemplateService promptTemplateService)
    {
        _llmClient = llmClient;
        _fileSystem = fileSystem;
        _settingsManager = settingsManager;
        _promptTemplateService = promptTemplateService;
    }

    public async Task<List<string>> GenerateSpecsAsync(string projetoId, string userIntent, string projectContext, List<string> approvedManifestosPaths)
    {
        var generatedSpecsPaths = new List<string>();

        foreach (var manifestoPath in approvedManifestosPaths)
        {
            var manifestoContent = await _fileSystem.ReadTextAsync(manifestoPath);

            var parameters = new Dictionary<string, string>
            {
                { "ProjectContext", projectContext ?? string.Empty },
                { "ManifestoContent", manifestoContent ?? string.Empty }
            };

            var systemPrompt = await _promptTemplateService.BuildPromptAsync("SpecFactoryPrompt.md", parameters, DefaultSpecFactoryPrompt);

            var llmResult = await _llmClient.GenerateTextAsync(systemPrompt, userIntent, requireJsonFormat: false);
            var llmResponse = llmResult.TextoResposta;

            var manifestoFileName = Path.GetFileNameWithoutExtension(manifestoPath);
            var basePath = await _settingsManager.GetWorkspacePathAsync();
            var specRelativePath = Path.Combine(
                "Projetos", // _workspaceSettings.ProjectsDirectoryName previously, now hardcoded or read from settings
                projetoId, 
                "Specs", 
                $"spec_{manifestoFileName}.md");
            
            var fullSpecPath = Path.Combine(basePath, specRelativePath);

            await _fileSystem.WriteTextAsync(fullSpecPath, llmResponse);
            generatedSpecsPaths.Add(fullSpecPath);
        }

        return generatedSpecsPaths;
    }
}
