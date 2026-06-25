using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using OrquestradorIA.Data.Configuration;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public class GatekeeperService : IGatekeeperService
{
    private readonly ISettingsManagerService _settingsManager;
    private readonly IFileSystemService _fileSystemService;

    public GatekeeperService(ISettingsManagerService settingsManager, IFileSystemService fileSystemService)
    {
        _settingsManager = settingsManager;
        _fileSystemService = fileSystemService;
    }

    public async Task<GatekeeperValidationResult> ValidatePlanAsync(
        RoutingResult plan, 
        List<string> currentProjectNugets, 
        List<string> proprietaryPackages)
    {
        var result = new GatekeeperValidationResult();

        // 1. Validação de Disco (Manifestos solicitados pela IA vs Manifestos no Disco)
        var basePath = await _settingsManager.GetWorkspacePathAsync();
        var manifestDirectory = Path.Combine(basePath, "Manifestos"); // Default name

        if (plan?.ManifestosNecessarios != null)
        {
            foreach (var manifesto in plan.ManifestosNecessarios)
            {
                var manifestoFileName = manifesto.EndsWith(".md", StringComparison.OrdinalIgnoreCase) 
                    ? manifesto 
                    : $"{manifesto}.md";

                var manifestoPath = Path.Combine(manifestDirectory, manifestoFileName);

                // Utilizando IFileSystemService para ler o disco
                // Aqui podemos apenas checar se existe usando o ReadText ou Directory (sendo restrito ao FileSystem)
                // Como não há método FileExists, lemos e checamos se está vazio (o serviço atual retorna vazio se não existe)
                var content = await _fileSystemService.ReadTextAsync(manifestoPath);
                
                if (!string.IsNullOrEmpty(content))
                {
                    result.ManifestosValidados.Add(manifesto);
                }
                else
                {
                    result.LacunasEncontradas.Add($"Manifesto '{manifesto}' não foi encontrado no disco.");
                }
            }
        }

        // 2. Oportunidades de Reuso sugeridas pela IA
        if (plan?.FerramentasSugeridas != null)
        {
            foreach (var ferramenta in plan.FerramentasSugeridas)
            {
                result.OportunidadesReuso.Add(ferramenta);
            }
        }

        // 3. Lógica de Negócio (Pacotes Órfãos)
        // Interseção: pacotes instalados no projeto atual que são proprietários (BaGet)
        var pacotesOrfaos = currentProjectNugets
            .Where(p => proprietaryPackages.Any(pp => pp.Equals(p, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        foreach (var pacote in pacotesOrfaos)
        {
            // Checagem se esse pacote já tem manifesto documentado (validação simples: se está na lista de Manifestos Validados)
            // Assumimos aqui que o nome do manifesto equivale ao nome do pacote.
            var jaDocumentado = result.ManifestosValidados.Any(m => m.Equals(pacote, StringComparison.OrdinalIgnoreCase));
            
            if (!jaDocumentado)
            {
                result.LacunasEncontradas.Add($"Pacote proprietário '{pacote}' em uso sem manifesto documentado validado no plano.");
            }
        }

        return result;
    }
}
