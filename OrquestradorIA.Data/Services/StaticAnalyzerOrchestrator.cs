using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public class StaticAnalyzerOrchestrator : IStaticAnalyzerOrchestrator
{
    private readonly IProjectScannerService _projectScanner;
    private readonly IXmlDocumentationScannerService _xmlScanner;
    private readonly IFileSystemService _fileSystem;

    public StaticAnalyzerOrchestrator(
        IProjectScannerService projectScanner,
        IXmlDocumentationScannerService xmlScanner,
        IFileSystemService fileSystem)
    {
        _projectScanner = projectScanner;
        _xmlScanner = xmlScanner;
        _fileSystem = fileSystem;
    }

    public async Task RunEnvironmentScanAsync(string projectDirectoryPath, string outputWorkspacePath)
    {
        try
        {
            if (!Directory.Exists(projectDirectoryPath))
            {
                throw new DirectoryNotFoundException($"Diretório de projeto não encontrado: {projectDirectoryPath}");
            }

            // 1. Buscar todos os arquivos .csproj
            var csprojFiles = Directory.GetFiles(projectDirectoryPath, "*.csproj", SearchOption.AllDirectories);
            var projectSb = new StringBuilder();

            foreach (var csproj in csprojFiles)
            {
                var result = await _projectScanner.ScanCsprojAsync(csproj);
                projectSb.AppendLine(result);
                projectSb.AppendLine("---");
            }

            // Gravar o resultado dos projetos
            var projectOutputPath = Path.Combine(outputWorkspacePath, "project.md");
            await _fileSystem.WriteTextAsync(projectOutputPath, projectSb.ToString());

            // 2. Buscar todos os arquivos .xml de documentação (assumindo que acompanham as dlls ou estão no projeto)
            var xmlFiles = Directory.GetFiles(projectDirectoryPath, "*.xml", SearchOption.AllDirectories);
            var catalogSb = new StringBuilder();

            foreach (var xml in xmlFiles)
            {
                var result = await _xmlScanner.ScanXmlDocsAsync(xml);
                catalogSb.AppendLine(result);
                catalogSb.AppendLine("---");
            }

            // Gravar o catálogo de reuso
            var catalogOutputPath = Path.Combine(outputWorkspacePath, "catalogo_reuso.md");
            await _fileSystem.WriteTextAsync(catalogOutputPath, catalogSb.ToString());
        }
        catch (Exception ex)
        {
            // Em um sistema real poderíamos fazer o log adequado aqui
            Console.WriteLine($"Erro crítico no StaticAnalyzerOrchestrator: {ex.Message}");
            throw;
        }
    }
}
