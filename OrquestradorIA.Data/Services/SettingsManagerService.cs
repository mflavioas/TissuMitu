using System.Threading.Tasks;
using OrquestradorIA.Data.Repositories;

namespace OrquestradorIA.Data.Services;

public class SettingsManagerService : ISettingsManagerService
{
    private readonly IConfiguracaoRepository _configuracaoRepository;
    private readonly IEncryptionService _encryptionService;

    public SettingsManagerService(IConfiguracaoRepository configuracaoRepository, IEncryptionService encryptionService)
    {
        _configuracaoRepository = configuracaoRepository;
        _encryptionService = encryptionService;
    }

    public Task<string> GetLlmProviderAsync() => _configuracaoRepository.ObterAsync("Llm_Provider", "LMStudio");
    public Task SetLlmProviderAsync(string provider) => _configuracaoRepository.SalvarAsync("Llm_Provider", provider);

    public Task<string> GetLlmBaseUrlAsync() => _configuracaoRepository.ObterAsync("Llm_BaseUrl", "http://localhost:1234/v1");
    public Task SetLlmBaseUrlAsync(string baseUrl) => _configuracaoRepository.SalvarAsync("Llm_BaseUrl", baseUrl);

    public Task<string> GetLlmModelNameAsync() => _configuracaoRepository.ObterAsync("Llm_ModelName", "local-model");
    public Task SetLlmModelNameAsync(string modelName) => _configuracaoRepository.SalvarAsync("Llm_ModelName", modelName);

    public Task<string> GetLlmEmbeddingModelNameAsync() => _configuracaoRepository.ObterAsync("Llm_EmbeddingModelName", "nomic-embed-text");
    public Task SetLlmEmbeddingModelNameAsync(string embeddingModelName) => _configuracaoRepository.SalvarAsync("Llm_EmbeddingModelName", embeddingModelName);

    public Task<string> GetWorkspacePathAsync() => _configuracaoRepository.ObterAsync("Workspace_Path", @"C:\WorkspaceIA");
    public Task SetWorkspacePathAsync(string workspacePath) => _configuracaoRepository.SalvarAsync("Workspace_Path", workspacePath);

    public Task<string> GetBaGetUrlAsync() => _configuracaoRepository.ObterAsync("BaGet_Url", "http://localhost:5000/v3/index.json");
    public Task SetBaGetUrlAsync(string baGetUrl) => _configuracaoRepository.SalvarAsync("BaGet_Url", baGetUrl);

    public Task<string> GetBaGetPackagePrefixAsync() => _configuracaoRepository.ObterAsync("BaGet_PackagePrefix", "Tissoft");
    public Task SetBaGetPackagePrefixAsync(string packagePrefix) => _configuracaoRepository.SalvarAsync("BaGet_PackagePrefix", packagePrefix);

    public Task<string> GetAiderExecutableAsync() => _configuracaoRepository.ObterAsync("Aider_Executable", "aider");
    public Task SetAiderExecutableAsync(string aiderExecutable) => _configuracaoRepository.SalvarAsync("Aider_Executable", aiderExecutable);

    public async Task<string> GetGitHubCopilotTokenAsync() 
    {
        var cipherText = await _configuracaoRepository.ObterAsync("GitHub_CopilotToken", string.Empty);
        return _encryptionService.Decrypt(cipherText);
    }
    
    public Task SetGitHubCopilotTokenAsync(string token) 
    {
        var cipherText = _encryptionService.Encrypt(token);
        return _configuracaoRepository.SalvarAsync("GitHub_CopilotToken", cipherText);
    }
}
