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

    public async Task<IEnumerable<ProjetoTelemetriaDto>> ObterTodosComTelemetriaAsync()
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT 
                p.Id, p.Nome, p.Status, p.DataCriacao,
                COALESCE(SUM(c.TotalTokens), 0) AS TotalTokensConsumidos,
                COALESCE(SUM(c.TempoExecucaoMs), 0) AS TempoTotalProcessamentoIAs,
                COUNT(c.Id) AS QuantidadeInteracoes
            FROM Projetos p
            LEFT JOIN ChatHistory c ON p.Id = c.ProjetoId
            GROUP BY p.Id, p.Nome, p.Status, p.DataCriacao";

        var result = await connection.QueryAsync<Projeto, int, long, int, ProjetoTelemetriaDto>(
            sql,
            (projeto, totalTokens, tempoMs, intCount) => new ProjetoTelemetriaDto(projeto, totalTokens, tempoMs, intCount),
            splitOn: "TotalTokensConsumidos"
        );

        return result;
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
