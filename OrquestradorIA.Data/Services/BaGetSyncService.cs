using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using OrquestradorIA.Data.Configuration;

namespace OrquestradorIA.Data.Services;

public class BaGetSyncService : IBaGetSyncService
{
    private readonly HttpClient _httpClient;
    private readonly ISettingsManagerService _settingsManager;

    public BaGetSyncService(HttpClient httpClient, ISettingsManagerService settingsManager)
    {
        _httpClient = httpClient;
        _settingsManager = settingsManager;
    }

    public async Task<List<string>> GetProprietaryPackagesAsync()
    {
        var result = new List<string>();

        try
        {
            var serverUrl = await _settingsManager.GetBaGetUrlAsync();
            var packagePrefix = await _settingsManager.GetBaGetPackagePrefixAsync();
            var url = $"{serverUrl.TrimEnd('/')}/query?q={packagePrefix}";
            var response = await _httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                // Se não retornar sucesso, retornamos a lista vazia
                return result;
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonString);

            if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in dataArray.EnumerateArray())
                {
                    if (item.TryGetProperty("id", out var idProp) && idProp.ValueKind == JsonValueKind.String)
                    {
                        var packageId = idProp.GetString();
                        if (!string.IsNullOrWhiteSpace(packageId))
                        {
                            result.Add(packageId);
                        }
                    }
                }
            }
        }
        catch (Exception)
        {
            // O servidor BaGet pode estar offline, tratamos retornando a lista vazia (falha segura)
            // Em ambiente real, seria adicionado um log (ILogger).
        }

        return result;
    }
}
