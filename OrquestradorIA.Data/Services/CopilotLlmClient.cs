using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using OrquestradorIA.Data.Domain;
using OrquestradorIA.Data.Configuration;

namespace OrquestradorIA.Data.Services;

public class CopilotLlmClient : ILLMApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ISettingsManagerService _settingsManager;
    private readonly IMemoryCache _cache;

    public CopilotLlmClient(HttpClient httpClient, ISettingsManagerService settingsManager, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _settingsManager = settingsManager;
        _cache = cache;
    }

    public async Task<LlmExecutionResult> GenerateTextAsync(string systemPrompt, string userPrompt, bool requireJsonFormat = false)
    {
        var cacheKey = $"copilot_cache_{GetStableHashCode(systemPrompt)}_{GetStableHashCode(userPrompt)}";

        if (_cache.TryGetValue(cacheKey, out LlmExecutionResult? cachedResult) && cachedResult != null)
        {
            return cachedResult;
        }

        var token = await _settingsManager.GetGitHubCopilotTokenAsync();
        if (string.IsNullOrEmpty(token))
        {
            throw new Exception("Token do GitHub Copilot não configurado. Acesse as configurações globais para conectar.");
        }

        var requestBody = new
        {
            model = await _settingsManager.GetLlmModelNameAsync(),
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.3
        };

        var jsonPayload = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.githubcopilot.com/chat/completions")
        {
            Content = content
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("Editor-Version", "vscode/1.85");

        var sw = Stopwatch.StartNew();
        var response = await _httpClient.SendAsync(request);
        
        if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        {
            // Simple rate limit handling
            await Task.Delay(5000);
            
            // Recreate request since it was already sent
            request = new HttpRequestMessage(HttpMethod.Post, "https://api.githubcopilot.com/chat/completions")
            {
                Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Add("Editor-Version", "vscode/1.85");
            
            response = await _httpClient.SendAsync(request);
        }

        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        sw.Stop();

        using var doc = JsonDocument.Parse(responseJson);
        var responseText = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        int promptTokens = 0;
        int completionTokens = 0;
        int totalTokens = 0;

        if (doc.RootElement.TryGetProperty("usage", out var usageProp))
        {
            if (usageProp.TryGetProperty("prompt_tokens", out var pt)) promptTokens = pt.GetInt32();
            if (usageProp.TryGetProperty("completion_tokens", out var ct)) completionTokens = ct.GetInt32();
            if (usageProp.TryGetProperty("total_tokens", out var tt)) totalTokens = tt.GetInt32();
        }

        var result = new LlmExecutionResult(responseText, promptTokens, completionTokens, totalTokens, sw.ElapsedMilliseconds);

        var cacheOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromHours(1));
        _cache.Set(cacheKey, result, cacheOptions);

        return result;
    }

    private static int GetStableHashCode(string str)
    {
        if (str == null) return 0;
        unchecked
        {
            int hash = 23;
            foreach (char c in str)
            {
                hash = hash * 31 + c;
            }
            return hash;
        }
    }
}
