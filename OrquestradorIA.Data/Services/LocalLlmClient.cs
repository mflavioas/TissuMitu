using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using OrquestradorIA.Data.Configuration;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public class LocalLlmClient : ILLMApiClient, IEmbeddingClient
{
    private readonly HttpClient _httpClient;
    private readonly ISettingsManagerService _settingsManager;

    public LocalLlmClient(HttpClient httpClient, ISettingsManagerService settingsManager)
    {
        _httpClient = httpClient;
        _settingsManager = settingsManager;
    }

    public async Task<LlmExecutionResult> GenerateTextAsync(string systemPrompt, string userPrompt, bool requireJsonFormat = false)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        var provider = await _settingsManager.GetLlmProviderAsync();
        var modelName = await _settingsManager.GetLlmModelNameAsync();
        var baseUrl = await _settingsManager.GetLlmBaseUrlAsync();
        // Assuming default values since these were not in ISettingsManagerService originally
        var temperature = 0.7; 
        var useThink = false;

        var finalSystemPrompt = systemPrompt;
        if (useThink)
        {
            finalSystemPrompt += "\n\nPor favor, pense passo a passo antes de responder.";
        }

        object payload;
        
        if (provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
        {
            payload = new
            {
                model = modelName,
                prompt = $"{finalSystemPrompt}\n\n{userPrompt}",
                stream = false,
                format = requireJsonFormat ? "json" : null,
                options = new
                {
                    temperature = temperature
                }
            };
        }
        else // LMStudio ou GitHub Copilot
        {
            payload = new
            {
                model = modelName,
                messages = new[]
                {
                    new { role = "system", content = finalSystemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = temperature,
                response_format = requireJsonFormat ? new { type = "json_object" } : null
            };
        }

        var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, baseUrl) { Content = content };

        if (provider.Equals("GitHub Copilot", StringComparison.OrdinalIgnoreCase))
        {
            var token = await _settingsManager.GetGitHubCopilotTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(responseString);
        stopwatch.Stop();

        string textoResposta = string.Empty;
        int promptTokens = 0;
        int completionTokens = 0;
        int totalTokens = 0;

        if (provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
        {
            if (jsonDoc.RootElement.TryGetProperty("response", out var responseProp))
            {
                textoResposta = responseProp.GetString() ?? string.Empty;
            }
            if (jsonDoc.RootElement.TryGetProperty("prompt_eval_count", out var pCount))
                promptTokens = pCount.GetInt32();
            if (jsonDoc.RootElement.TryGetProperty("eval_count", out var eCount))
                completionTokens = eCount.GetInt32();
            totalTokens = promptTokens + completionTokens;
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
                        textoResposta = contentProp.GetString() ?? string.Empty;
                    }
                }
            }
            if (jsonDoc.RootElement.TryGetProperty("usage", out var usageProp))
            {
                if (usageProp.TryGetProperty("prompt_tokens", out var pToken))
                    promptTokens = pToken.GetInt32();
                if (usageProp.TryGetProperty("completion_tokens", out var cToken))
                    completionTokens = cToken.GetInt32();
                if (usageProp.TryGetProperty("total_tokens", out var tToken))
                    totalTokens = tToken.GetInt32();
            }
        }

        return new LlmExecutionResult(textoResposta, promptTokens, completionTokens, totalTokens, stopwatch.ElapsedMilliseconds);
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var provider = await _settingsManager.GetLlmProviderAsync();
        var baseUrlStr = await _settingsManager.GetLlmBaseUrlAsync();
        var embeddingModelName = await _settingsManager.GetLlmEmbeddingModelNameAsync();

        object payload;
        string endpoint;

        if (provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
        {
            var baseUri = new Uri(baseUrlStr);
            endpoint = $"{baseUri.Scheme}://{baseUri.Authority}/api/embeddings";
            
            payload = new
            {
                model = embeddingModelName,
                prompt = text
            };
        }
        else
        {
            // LMStudio / GitHub Copilot
            var baseUri = new Uri(baseUrlStr);
            endpoint = $"{baseUri.Scheme}://{baseUri.Authority}/v1/embeddings";

            payload = new
            {
                model = embeddingModelName,
                input = text
            };
        }

        var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = content };

        if (provider.Equals("GitHub Copilot", StringComparison.OrdinalIgnoreCase))
        {
            var token = await _settingsManager.GetGitHubCopilotTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(responseString);

        if (provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
        {
            if (jsonDoc.RootElement.TryGetProperty("embedding", out var embeddingProp))
            {
                var length = embeddingProp.GetArrayLength();
                var result = new float[length];
                for (int i = 0; i < length; i++)
                {
                    result[i] = embeddingProp[i].GetSingle();
                }
                return result;
            }
        }
        else // LMStudio
        {
            if (jsonDoc.RootElement.TryGetProperty("data", out var dataProp) && dataProp.GetArrayLength() > 0)
            {
                var firstData = dataProp[0];
                if (firstData.TryGetProperty("embedding", out var embeddingProp))
                {
                    var length = embeddingProp.GetArrayLength();
                    var result = new float[length];
                    for (int i = 0; i < length; i++)
                    {
                        result[i] = embeddingProp[i].GetSingle();
                    }
                    return result;
                }
            }
        }

        return Array.Empty<float>();
    }
}
