using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface ISettingsManagerService
{
    Task<string> GetLlmProviderAsync();
    Task SetLlmProviderAsync(string provider);

    Task<string> GetLlmBaseUrlAsync();
    Task SetLlmBaseUrlAsync(string baseUrl);

    Task<string> GetLlmModelNameAsync();
    Task SetLlmModelNameAsync(string modelName);

    Task<string> GetLlmEmbeddingModelNameAsync();
    Task SetLlmEmbeddingModelNameAsync(string embeddingModelName);

    Task<string> GetWorkspacePathAsync();
    Task SetWorkspacePathAsync(string workspacePath);

    Task<string> GetBaGetUrlAsync();
    Task SetBaGetUrlAsync(string baGetUrl);

    Task<string> GetBaGetPackagePrefixAsync();
    Task SetBaGetPackagePrefixAsync(string packagePrefix);

    Task<string> GetAiderExecutableAsync();
    Task SetAiderExecutableAsync(string aiderExecutable);

    Task<string> GetGitHubCopilotTokenAsync();
    Task SetGitHubCopilotTokenAsync(string token);
}
