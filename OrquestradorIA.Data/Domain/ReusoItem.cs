namespace OrquestradorIA.Data.Domain;

public record ReusoItem
{
    public string Id { get; init; } = string.Empty;
    public string NomeClasse { get; init; } = string.Empty;
    public string Descricao { get; init; } = string.Empty;
    public string VetorJson { get; init; } = string.Empty;
}
