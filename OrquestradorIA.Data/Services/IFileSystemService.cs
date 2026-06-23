using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IFileSystemService
{
    Task InitializeWorkspaceAsync();
    Task WriteTextAsync(string path, string content);
    Task<string> ReadTextAsync(string path);
    Task AppendLineAsync(string path, string line);
    Task<string[]> GetFilesAsync(string path, string searchPattern = "*.*");
}
