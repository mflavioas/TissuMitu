using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace OrquestradorIA.Data.Data;

public class SQLiteDbInitializer
{
    private readonly string _connectionString;

    public SQLiteDbInitializer(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? @"Data Source=C:\WorkspaceIA\orquestrador.sqlite";
    }

    public void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var createProjetosTable = @"
            CREATE TABLE IF NOT EXISTS Projetos (
                Id TEXT PRIMARY KEY,
                Nome TEXT NOT NULL,
                Status TEXT NOT NULL,
                DataCriacao DATETIME NOT NULL
            );
        ";

        var createChatHistoryTable = @"
            CREATE TABLE IF NOT EXISTS ChatHistory (
                Id TEXT PRIMARY KEY,
                ProjetoId TEXT NOT NULL,
                Role TEXT NOT NULL,
                Conteudo TEXT NOT NULL,
                Timestamp DATETIME NOT NULL,
                TempoExecucaoMs INTEGER,
                PromptTokens INTEGER,
                CompletionTokens INTEGER,
                TotalTokens INTEGER,
                FOREIGN KEY (ProjetoId) REFERENCES Projetos (Id)
            );
        ";

        var createCatalogoReusoTable = @"
            CREATE TABLE IF NOT EXISTS CatalogoReusoVetorial (
                Id TEXT PRIMARY KEY,
                NomeClasse TEXT NOT NULL,
                Descricao TEXT NOT NULL,
                VetorJson TEXT NOT NULL
            );
        ";

        var createConfiguracoesTable = @"
            CREATE TABLE IF NOT EXISTS Configuracoes (
                Chave TEXT PRIMARY KEY,
                Valor TEXT
            );
        ";

        connection.Execute(createProjetosTable);
        connection.Execute(createChatHistoryTable);
        connection.Execute(createCatalogoReusoTable);
        connection.Execute(createConfiguracoesTable);

        // Auto-migrate ChatHistory for new observability columns
        var alterColumns = new[] { "TempoExecucaoMs", "PromptTokens", "CompletionTokens", "TotalTokens" };
        foreach (var col in alterColumns)
        {
            try
            {
                connection.Execute($"ALTER TABLE ChatHistory ADD COLUMN {col} INTEGER;");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 1)
            {
                // ErrorCode 1 is usually "duplicate column name" in SQLite when doing ALTER TABLE ADD COLUMN
                // We ignore it since the column already exists.
            }
        }
    }
}
