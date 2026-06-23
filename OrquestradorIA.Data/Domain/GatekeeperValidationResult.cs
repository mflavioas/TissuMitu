using System.Collections.Generic;

namespace OrquestradorIA.Data.Domain;

public record GatekeeperValidationResult
{
    public List<string> ManifestosValidados { get; init; } = new();
    public List<string> OportunidadesReuso { get; init; } = new();
    public List<string> LacunasEncontradas { get; init; } = new();
}
