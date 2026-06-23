using System.Collections.Generic;

namespace OrquestradorIA.Data.Domain;

public record RoutingResult
{
    public List<string> ManifestosNecessarios { get; init; } = new();
    public List<string> FerramentasSugeridas { get; init; } = new();
    public string Analise { get; init; } = string.Empty;
}
