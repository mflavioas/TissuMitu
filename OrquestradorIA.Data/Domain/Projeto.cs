using System;

namespace OrquestradorIA.Data.Domain;

public record Projeto
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Nome { get; init; } = string.Empty;
    public string Status { get; init; } = "Novo";
    public DateTime DataCriacao { get; init; } = DateTime.UtcNow;
}
