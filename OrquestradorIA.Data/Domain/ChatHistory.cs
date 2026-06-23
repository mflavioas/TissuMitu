using System;

namespace OrquestradorIA.Data.Domain;

public record ChatHistory
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string ProjetoId { get; init; } = string.Empty;
    public string Role { get; init; } = "user";
    public string Conteudo { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
