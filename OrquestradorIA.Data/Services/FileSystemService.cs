using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace OrquestradorIA.Data.Services;

public class FileSystemService : IFileSystemService
{
    private readonly string _basePath;

    public FileSystemService(IConfiguration configuration)
    {
        _basePath = configuration["WorkspaceBasePath"] ?? @"C:\WorkspaceIA";
    }

    public Task InitializeWorkspaceAsync()
    {
        var projetosPath = Path.Combine(_basePath, "Projetos");
        var manifestosPath = Path.Combine(_basePath, "Manifestos");

        if (!Directory.Exists(projetosPath))
        {
            Directory.CreateDirectory(projetosPath);
        }

        if (!Directory.Exists(manifestosPath))
        {
            Directory.CreateDirectory(manifestosPath);
        }

        return Task.CompletedTask;
    }

    public async Task WriteTextAsync(string path, string content)
    {
        var fullPath = GetFullPath(path);
        EnsureDirectoryExists(fullPath);
        await File.WriteAllTextAsync(fullPath, content);
    }

    public async Task<string> ReadTextAsync(string path)
    {
        var fullPath = GetFullPath(path);
        if (!File.Exists(fullPath))
        {
            return string.Empty;
        }
        return await File.ReadAllTextAsync(fullPath);
    }

    public async Task AppendLineAsync(string path, string line)
    {
        var fullPath = GetFullPath(path);
        EnsureDirectoryExists(fullPath);
        await File.AppendAllLinesAsync(fullPath, new[] { line });
    }

    public Task<string[]> GetFilesAsync(string path, string searchPattern = "*.*")
    {
        var fullPath = GetFullPath(path);
        if (!Directory.Exists(fullPath))
        {
            return Task.FromResult(System.Array.Empty<string>());
        }
        return Task.FromResult(Directory.GetFiles(fullPath, searchPattern));
    }

    private string GetFullPath(string relativeOrAbsolutePath)
    {
        if (Path.IsPathRooted(relativeOrAbsolutePath))
        {
            return relativeOrAbsolutePath;
        }
        return Path.Combine(_basePath, relativeOrAbsolutePath);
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
