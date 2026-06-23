using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using OrquestradorIA.Data.Configuration;

namespace OrquestradorIA.Data.Services;

public class LocalLlmClient : ILLMApiClient
{
    private readonly HttpClient _httpClient;
    private readonly LlmSettings _settings;

    public LocalLlmClient(HttpClient httpClient, IOptions<LlmSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    public async Task<string> GenerateTextAsync(string systemPrompt, string userPrompt, bool requireJsonFormat = false)
    {
        var finalSystemPrompt = systemPrompt;
        if (_settings.UseThink)
        {
            finalSystemPrompt += "\n\nPor favor, pense passo a passo antes de responder.";
        }

        object payload;
        
        if (_settings.Provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
        {
            payload = new
            {
                model = _settings.ModelName,
                prompt = $"{finalSystemPrompt}\n\n{userPrompt}",
                stream = false,
                format = requireJsonFormat ? "json" : null,
                options = new
                {
                    temperature = _settings.Temperature
                }
            };
        }
        else // LMStudio / Padrão OpenAI
        {
            payload = new
            {
                model = _settings.ModelName,
                messages = new[]
                {
                    new { role = "system", content = finalSystemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = _settings.Temperature,
                response_format = requireJsonFormat ? new { type = "json_object" } : null
            };
        }

        var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(_settings.BaseUrl, content);
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(responseString);

        if (_settings.Provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
        {
            if (jsonDoc.RootElement.TryGetProperty("response", out var responseProp))
            {
                return responseProp.GetString() ?? string.Empty;
            }
        }
        else // LMStudio
        {
            if (jsonDoc.RootElement.TryGetProperty("choices", out var choicesProp) && choicesProp.GetArrayLength() > 0)
            {
                var firstChoice = choicesProp[0];
                if (firstChoice.TryGetProperty("message", out var messageProp))
                {
                    if (messageProp.TryGetProperty("content", out var contentProp))
                    {
                        return contentProp.GetString() ?? string.Empty;
                    }
                }
            }
        }

        return string.Empty;
    }
}
