using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public class GitHubAuthService : IGitHubAuthService
{
    private readonly HttpClient _httpClient;
    // TODO: Adicionar o Client ID do GitHub App da organização via appsettings.json. 
    // MOCK_CLIENT_ID ativa o bypass para testes locais se não configurado.
    private const string ClientId = "MOCK_CLIENT_ID"; 

    public GitHubAuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<DeviceFlowResponse> InitiateDeviceFlowAsync()
    {
        if (ClientId == "MOCK_CLIENT_ID")
        {
            return new DeviceFlowResponse
            {
                DeviceCode = "mock_device_code",
                UserCode = "ABCD-1234",
                VerificationUri = "https://github.com/login/device",
                ExpiresIn = 900,
                Interval = 5
            };
        }

        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("client_id", ClientId)
        });

        var response = await _httpClient.PostAsync("https://github.com/login/device/code", content);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        return new DeviceFlowResponse
        {
            DeviceCode = doc.RootElement.GetProperty("device_code").GetString() ?? "",
            UserCode = doc.RootElement.GetProperty("user_code").GetString() ?? "",
            VerificationUri = doc.RootElement.GetProperty("verification_uri").GetString() ?? "",
            ExpiresIn = doc.RootElement.GetProperty("expires_in").GetInt32(),
            Interval = doc.RootElement.GetProperty("interval").GetInt32()
        };
    }

    public async Task<string> PollForAccessTokenAsync(DeviceFlowResponse deviceFlow)
    {
        if (ClientId == "MOCK_CLIENT_ID")
        {
            // Simula o tempo que o usuário leva para ir na URL e digitar o código
            await Task.Delay(3000); 
            return "gho_mock_token_gerado_com_sucesso_123456789";
        }

        var expireTime = DateTime.UtcNow.AddSeconds(deviceFlow.ExpiresIn);
        var intervalMs = deviceFlow.Interval * 1000;

        while (DateTime.UtcNow < expireTime)
        {
            await Task.Delay(intervalMs);

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", ClientId),
                new KeyValuePair<string, string>("device_code", deviceFlow.DeviceCode),
                new KeyValuePair<string, string>("grant_type", "urn:ietf:params:oauth:grant-type:device_code")
            });

            var response = await _httpClient.PostAsync("https://github.com/login/oauth/access_token", content);
            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("error", out var errorElement))
            {
                var error = errorElement.GetString();
                if (error == "authorization_pending")
                {
                    continue; // Usuário ainda não autorizou, continuar polling
                }
                else if (error == "slow_down")
                {
                    intervalMs += 5000; // GitHub pede para desacelerar
                    continue;
                }
                else
                {
                    throw new Exception($"Erro de autorização no GitHub: {error}");
                }
            }

            if (doc.RootElement.TryGetProperty("access_token", out var tokenElement))
            {
                return tokenElement.GetString() ?? throw new Exception("Token vazio retornado pelo GitHub.");
            }
        }

        throw new TimeoutException("O tempo limite para autorização expirou.");
    }
}
