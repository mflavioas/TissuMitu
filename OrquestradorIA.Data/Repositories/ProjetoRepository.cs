using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Repositories;

public class ProjetoRepository : IProjetoRepository
{
    private readonly string _connectionString;

    public ProjetoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? @"Data Source=C:\WorkspaceIA\orquestrador.sqlite";
    }

    private IDbConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    public async Task<IEnumerable<Projeto>> ObterTodosAsync()
    {
        using var connection = CreateConnection();
        var sql = "SELECT * FROM Projetos";
        return await connection.QueryAsync<Projeto>(sql);
    }

    public async Task InserirAsync(Projeto projeto)
    {
        using var connection = CreateConnection();
        var sql = @"
            INSERT INTO Projetos (Id, Nome, Status, DataCriacao)
            VALUES (@Id, @Nome, @Status, @DataCriacao);";
        await connection.ExecuteAsync(sql, projeto);
    }

    public async Task AtualizarStatusAsync(string id, string status)
    {
        using var connection = CreateConnection();
        var sql = @"
            UPDATE Projetos
            SET Status = @Status
            WHERE Id = @Id;";
        await connection.ExecuteAsync(sql, new { Id = id, Status = status });
    }
}
