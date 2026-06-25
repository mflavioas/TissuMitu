using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public class RoutingAgentService : IRoutingAgentService
{
    private readonly ILLMApiClient _llmClient;
    private readonly IPromptTemplateService _promptTemplateService;

    private const string DefaultRoutingPrompt = @"Você é um Arquiteto Roteador de Software Sênior. 
Sua responsabilidade é analisar a intenção do usuário e determinar quais manifestos e ferramentas serão necessários para implementar a solução.

# Contexto do Projeto
{{ProjectContextMarkdown}}

# Catálogo de Reuso
{{ReuseCatalogMarkdown}}

# Catálogo de Manifestos Disponíveis
{{ManifestCatalogMarkdown}}

Você deve retornar ESTRITAMENTE um JSON no seguinte formato (e nada mais):
{
    ""ManifestosNecessarios"": [""nome_do_manifesto_1"", ""nome_do_manifesto_2""],
    ""FerramentasSugeridas"": [""ferramenta_1"", ""ferramenta_2""],
    ""Analise"": ""Sua análise breve e direta justificando as escolhas.""
}";

    public RoutingAgentService(ILLMApiClient llmClient, IPromptTemplateService promptTemplateService)
    {
        _llmClient = llmClient;
        _promptTemplateService = promptTemplateService;
    }

    public async Task<RoutingResult> EvaluateIntentAsync(
        string userIntent, 
        string projectContextMarkdown, 
        string reuseCatalogMarkdown, 
        string manifestCatalogMarkdown)
    {
        var parameters = new Dictionary<string, string>
        {
            { "ProjectContextMarkdown", projectContextMarkdown ?? string.Empty },
            { "ReuseCatalogMarkdown", reuseCatalogMarkdown ?? string.Empty },
            { "ManifestCatalogMarkdown", manifestCatalogMarkdown ?? string.Empty }
        };

        var systemPrompt = await _promptTemplateService.BuildPromptAsync("RoutingAgentPrompt.md", parameters, DefaultRoutingPrompt);

        var llmResult = await _llmClient.GenerateTextAsync(systemPrompt, userIntent, requireJsonFormat: true);
        var responseJson = llmResult.TextoResposta;

        if (string.IsNullOrWhiteSpace(responseJson))
        {
            return new RoutingResult { Analise = "Erro: Resposta vazia da IA." };
        }

        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<RoutingResult>(responseJson, options);
            return result ?? new RoutingResult { Analise = "Erro: Falha ao desserializar JSON." };
        }
        catch (Exception ex)
        {
            return new RoutingResult { Analise = $"Erro ao processar JSON: {ex.Message}\nRaw JSON: {responseJson}" };
        }
    }
}
