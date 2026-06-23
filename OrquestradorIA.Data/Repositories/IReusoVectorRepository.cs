using System.Collections.Generic;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Repositories;

public interface IReusoVectorRepository
{
    Task InserirOuAtualizarAsync(ReusoItem item);
    Task<List<ReusoItem>> ObterTodosAsync();
}
