using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IStaticAnalyzerOrchestrator
{
    Task RunEnvironmentScanAsync(string projectDirectoryPath, string outputWorkspacePath);
}
