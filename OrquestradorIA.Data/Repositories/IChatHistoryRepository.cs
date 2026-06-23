using System.Collections.Generic;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Repositories;

public interface IChatHistoryRepository
{
    Task<IEnumerable<ChatHistory>> ObterPorProjetoAsync(string projetoId);
    Task InserirAsync(ChatHistory chat);
}
