using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Repositories;

public class ReusoVectorRepository : IReusoVectorRepository
{
    private readonly string _connectionString;

    public ReusoVectorRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? @"Data Source=C:\WorkspaceIA\orquestrador.sqlite";
    }

    public async Task InserirOuAtualizarAsync(ReusoItem item)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO CatalogoReusoVetorial (Id, NomeClasse, Descricao, VetorJson)
            VALUES (@Id, @NomeClasse, @Descricao, @VetorJson)
            ON CONFLICT(Id) DO UPDATE SET
                NomeClasse = excluded.NomeClasse,
                Descricao = excluded.Descricao,
                VetorJson = excluded.VetorJson;";

        await connection.ExecuteAsync(sql, item);
    }

    public async Task<List<ReusoItem>> ObterTodosAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = "SELECT * FROM CatalogoReusoVetorial";
        var result = await connection.QueryAsync<ReusoItem>(sql);
        return result.ToList();
    }
}
