using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OrquestradorIA.Data.Services;

public class ProjectScannerService : IProjectScannerService
{
    public Task<string> ScanCsprojAsync(string csprojFilePath)
    {
        try
        {
            if (!File.Exists(csprojFilePath))
            {
                throw new FileNotFoundException($"Arquivo .csproj não encontrado: {csprojFilePath}");
            }

            var doc = XDocument.Load(csprojFilePath);
            var projectNode = doc.Element("Project");

            if (projectNode == null)
            {
                return Task.FromResult($"**Projeto:** {Path.GetFileName(csprojFilePath)}\n**Erro:** Arquivo csproj inválido ou tag raiz <Project> não encontrada.");
            }

            // Descobrir o tipo do projeto
            var sdkAttribute = projectNode.Attribute("Sdk")?.Value;
            var outputTypeNode = projectNode.Descendants("OutputType").FirstOrDefault();
            var outputType = outputTypeNode?.Value;

            string tipoProjeto = "Class Library";
            if (!string.IsNullOrEmpty(sdkAttribute) && sdkAttribute.Contains("Web", StringComparison.OrdinalIgnoreCase))
            {
                tipoProjeto = "Web / API";
            }
            else if (!string.IsNullOrEmpty(outputType) && outputType.Equals("Exe", StringComparison.OrdinalIgnoreCase))
            {
                tipoProjeto = "Worker / Console";
            }

            // Descobrir TargetFramework
            var targetFramework = projectNode.Descendants("TargetFramework").FirstOrDefault()?.Value ?? "Desconhecido";

            // Descobrir Pacotes (PackageReferences)
            var packages = projectNode.Descendants("PackageReference")
                .Select(pr => pr.Attribute("Include")?.Value)
                .Where(v => !string.IsNullOrEmpty(v))
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine($"**Projeto:** {Path.GetFileName(csprojFilePath)}");
            sb.AppendLine($"**Tipo:** {tipoProjeto}");
            sb.AppendLine($"**Framework:** {targetFramework}");
            
            if (packages.Any())
            {
                sb.AppendLine($"**Pacotes Encontrados:** {string.Join(", ", packages)}");
            }
            else
            {
                sb.AppendLine("**Pacotes Encontrados:** Nenhum");
            }

            return Task.FromResult(sb.ToString());
        }
        catch (Exception ex)
        {
            return Task.FromResult($"**Projeto:** {Path.GetFileName(csprojFilePath)}\n**Erro ao processar:** {ex.Message}");
        }
    }
}
