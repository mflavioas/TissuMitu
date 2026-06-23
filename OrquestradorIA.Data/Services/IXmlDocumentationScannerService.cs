using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IXmlDocumentationScannerService
{
    Task<string> ScanXmlDocsAsync(string xmlFilePath);
}
