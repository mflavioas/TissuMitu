using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Repositories;

public class ChatHistoryRepository : IChatHistoryRepository
{
    private readonly string _connectionString;

    public ChatHistoryRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? @"Data Source=C:\WorkspaceIA\orquestrador.sqlite";
    }

    private IDbConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    public async Task<IEnumerable<ChatHistory>> ObterPorProjetoAsync(string projetoId)
    {
        using var connection = CreateConnection();
        var sql = @"
            SELECT * FROM ChatHistory 
            WHERE ProjetoId = @ProjetoId 
            ORDER BY Timestamp ASC";
        return await connection.QueryAsync<ChatHistory>(sql, new { ProjetoId = projetoId });
    }

    public async Task InserirAsync(ChatHistory chat)
    {
        using var connection = CreateConnection();
        var sql = @"
            INSERT INTO ChatHistory (Id, ProjetoId, Role, Conteudo, Timestamp, TempoExecucaoMs, PromptTokens, CompletionTokens, TotalTokens)
            VALUES (@Id, @ProjetoId, @Role, @Conteudo, @Timestamp, @TempoExecucaoMs, @PromptTokens, @CompletionTokens, @TotalTokens);";
        await connection.ExecuteAsync(sql, chat);
    }
}
