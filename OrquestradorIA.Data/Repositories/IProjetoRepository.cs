using System.Collections.Generic;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Repositories;

public interface IProjetoRepository
{
    Task<IEnumerable<Projeto>> ObterTodosAsync();
    Task<IEnumerable<ProjetoTelemetriaDto>> ObterTodosComTelemetriaAsync();
    Task InserirAsync(Projeto projeto);
    Task AtualizarStatusAsync(string id, string status);
}
