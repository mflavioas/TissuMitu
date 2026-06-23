using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IBaGetSyncService
{
    Task<List<string>> GetProprietaryPackagesAsync();
}
