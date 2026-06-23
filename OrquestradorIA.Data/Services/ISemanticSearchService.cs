using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface ISemanticSearchService
{
    Task<string> BuscarContextoRelevanteAsync(string userIntent, int maxItems = 5);
}
