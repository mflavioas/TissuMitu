using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public class PromptTemplateService : IPromptTemplateService
{
    private readonly string _promptsDirectory;

    public PromptTemplateService()
    {
        // Define o caminho C:\WorkspaceIA\Prompts como base, 
        // mas em um cenário real usamos AppDomain.CurrentDomain.BaseDirectory 
        // para garantir que funcione em qualquer lugar sem quebrar.
        _promptsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Prompts");
    }

    public async Task<string> BuildPromptAsync(string promptFileName, Dictionary<string, string> parameters, string fallbackPrompt)
    {
        // 1. Garantir que o diretório base existe
        if (!Directory.Exists(_promptsDirectory))
        {
            Directory.CreateDirectory(_promptsDirectory);
        }

        var filePath = Path.Combine(_promptsDirectory, promptFileName);
        string templateContent;

        // 2. Failsafe: Se o arquivo não existir, cria usando o fallbackPrompt
        if (!File.Exists(filePath))
        {
            // Salva o arquivo no disco de forma assíncrona com UTF-8 para preservar acentuação
            await File.WriteAllTextAsync(filePath, fallbackPrompt ?? string.Empty, Encoding.UTF8);
            templateContent = fallbackPrompt ?? string.Empty;
        }
        else
        {
            // Lê o conteúdo atual do disco
            templateContent = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
        }

        // 3. Aplica a interpolação das variáveis
        if (parameters != null)
        {
            foreach (var parameter in parameters)
            {
                // Substitui {{Chave}} pelo Valor
                var replaceKey = $"{{{{{parameter.Key}}}}}";
                templateContent = templateContent.Replace(replaceKey, parameter.Value);
            }
        }

        return templateContent;
    }
}
