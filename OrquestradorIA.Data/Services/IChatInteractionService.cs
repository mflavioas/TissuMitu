using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IChatInteractionService
{
    Task<string> SendProjectMessageAsync(string projetoId, string userMessage, string? currentSpecPathFocus = null);
}
