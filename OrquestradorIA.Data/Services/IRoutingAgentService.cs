using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public interface IRoutingAgentService
{
    Task<RoutingResult> EvaluateIntentAsync(string userIntent, string projectContextMarkdown, string reuseCatalogMarkdown, string manifestCatalogMarkdown);
}
