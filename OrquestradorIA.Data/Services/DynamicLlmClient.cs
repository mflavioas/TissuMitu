using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public class DynamicLlmClient : ILLMApiClient
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ISettingsManagerService _settingsManager;

    public DynamicLlmClient(IServiceProvider serviceProvider, ISettingsManagerService settingsManager)
    {
        _serviceProvider = serviceProvider;
        _settingsManager = settingsManager;
    }

    public async Task<LlmExecutionResult> GenerateTextAsync(string systemPrompt, string userPrompt, bool requireJsonFormat = false)
    {
        var provider = await _settingsManager.GetLlmProviderAsync();

        ILLMApiClient client;
        if (provider == "GitHub Copilot")
        {
            client = _serviceProvider.GetRequiredService<CopilotLlmClient>();
        }
        else
        {
            client = _serviceProvider.GetRequiredService<LocalLlmClient>();
        }

        return await client.GenerateTextAsync(systemPrompt, userPrompt, requireJsonFormat);
    }
}
