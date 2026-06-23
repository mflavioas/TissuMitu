using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface ISpecFactoryService
{
    Task<List<string>> GenerateSpecsAsync(string projetoId, string userIntent, string projectContext, List<string> approvedManifestosPaths);
}
