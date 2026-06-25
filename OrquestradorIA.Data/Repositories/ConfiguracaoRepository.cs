using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace OrquestradorIA.Data.Repositories;

public class ConfiguracaoRepository : IConfiguracaoRepository
{
    private readonly string _connectionString;

    public ConfiguracaoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? @"Data Source=C:\WorkspaceIA\orquestrador.sqlite";
    }

    public async Task SalvarAsync(string chave, string valor)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync(
            "INSERT OR REPLACE INTO Configuracoes (Chave, Valor) VALUES (@Chave, @Valor);",
            new { Chave = chave, Valor = valor });
    }

    public async Task<string> ObterAsync(string chave, string valorPadrao = "")
    {
        using var connection = new SqliteConnection(_connectionString);
        var valor = await connection.QueryFirstOrDefaultAsync<string>(
            "SELECT Valor FROM Configuracoes WHERE Chave = @Chave;",
            new { Chave = chave });

        return valor ?? valorPadrao;
    }
}
