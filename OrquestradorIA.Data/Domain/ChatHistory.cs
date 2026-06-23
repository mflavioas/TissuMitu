using System;

namespace OrquestradorIA.Data.Domain;

public record ChatHistory
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string ProjetoId { get; init; } = string.Empty;
    public string Role { get; init; } = "user";
    public string Conteudo { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    // Observability metrics
    public long? TempoExecucaoMs { get; init; }
    public int? PromptTokens { get; init; }
    public int? CompletionTokens { get; init; }
    public int? TotalTokens { get; init; }
}
