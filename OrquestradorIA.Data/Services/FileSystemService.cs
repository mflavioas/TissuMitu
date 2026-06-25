using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace OrquestradorIA.Data.Services;

public class FileSystemService : IFileSystemService
{
    private readonly ISettingsManagerService _settingsManager;

    public FileSystemService(ISettingsManagerService settingsManager)
    {
        _settingsManager = settingsManager;
    }

    public async Task InitializeWorkspaceAsync()
    {
        var basePath = await _settingsManager.GetWorkspacePathAsync();
        var projetosPath = Path.Combine(basePath, "Projetos");
        var manifestosPath = Path.Combine(basePath, "Manifestos");

        if (!Directory.Exists(projetosPath))
        {
            Directory.CreateDirectory(projetosPath);
        }

        if (!Directory.Exists(manifestosPath))
        {
            Directory.CreateDirectory(manifestosPath);
        }
    }

    public async Task WriteTextAsync(string path, string content)
    {
        var fullPath = await GetFullPathAsync(path);
        EnsureDirectoryExists(fullPath);
        await File.WriteAllTextAsync(fullPath, content);
    }

    public async Task<string> ReadTextAsync(string path)
    {
        var fullPath = await GetFullPathAsync(path);
        if (!File.Exists(fullPath))
        {
            return string.Empty;
        }
        return await File.ReadAllTextAsync(fullPath);
    }

    public async Task AppendLineAsync(string path, string line)
    {
        var fullPath = await GetFullPathAsync(path);
        EnsureDirectoryExists(fullPath);
        await File.AppendAllLinesAsync(fullPath, new[] { line });
    }

    public async Task<string[]> GetFilesAsync(string path, string searchPattern = "*.*")
    {
        var fullPath = await GetFullPathAsync(path);
        if (!Directory.Exists(fullPath))
        {
            return System.Array.Empty<string>();
        }
        return Directory.GetFiles(fullPath, searchPattern);
    }

    private async Task<string> GetFullPathAsync(string relativeOrAbsolutePath)
    {
        if (Path.IsPathRooted(relativeOrAbsolutePath))
        {
            return relativeOrAbsolutePath;
        }
        var basePath = await _settingsManager.GetWorkspacePathAsync();
        return Path.Combine(basePath, relativeOrAbsolutePath);
    }

    private void EnsureDirectoryExists(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
