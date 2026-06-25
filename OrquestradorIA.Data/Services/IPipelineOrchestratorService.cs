using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public interface IPipelineOrchestratorService
{
    event Action OnPipelineProgressChanged;
    event Action<string> OnLogReceived;

    List<PipelineSpecItem> CurrentSpecs { get; }
    bool IsRunning { get; }
    int TotalSpecs { get; }
    int CompletedSpecs { get; }

    Task IniciarEsteiraAsync(string projetoId, string repositorioAlvoPath);
}
