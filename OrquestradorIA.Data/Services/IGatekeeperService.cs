using System.Collections.Generic;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public interface IGatekeeperService
{
    Task<GatekeeperValidationResult> ValidatePlanAsync(RoutingResult plan, List<string> currentProjectNugets, List<string> proprietaryPackages);
}
