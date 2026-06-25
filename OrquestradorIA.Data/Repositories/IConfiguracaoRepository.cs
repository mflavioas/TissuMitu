using System.Threading.Tasks;

namespace OrquestradorIA.Data.Repositories;

public interface IConfiguracaoRepository
{
    Task SalvarAsync(string chave, string valor);
    Task<string> ObterAsync(string chave, string valorPadrao = "");
}
