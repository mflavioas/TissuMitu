using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IProjectScannerService
{
    Task<string> ScanCsprojAsync(string csprojFilePath);
}
