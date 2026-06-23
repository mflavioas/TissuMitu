using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface ICodeReviewService
{
    Task<string> ReviewCodeAgainstSpecAsync(string projetoId, string codeFilePath, string specFilePath);
}
