using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using OrquestradorIA.Data.Data;

namespace OrquestradorIA.Data.Repositories;

public class ConfiguracaoRepository : IConfiguracaoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ConfiguracaoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task SalvarAsync(string chave, string valor)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(
            "INSERT OR REPLACE INTO Configuracoes (Chave, Valor) VALUES (@Chave, @Valor);",
            new { Chave = chave, Valor = valor });
    }

    public async Task<string> ObterAsync(string chave, string valorPadrao = "")
    {
        using var connection = _connectionFactory.CreateConnection();
        var valor = await connection.QueryFirstOrDefaultAsync<string>(
            "SELECT Valor FROM Configuracoes WHERE Chave = @Chave;",
            new { Chave = chave });

        return valor ?? valorPadrao;
    }
}
