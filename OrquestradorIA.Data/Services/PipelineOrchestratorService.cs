using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;
using OrquestradorIA.Data.Repositories;

namespace OrquestradorIA.Data.Services;

public class PipelineOrchestratorService : IPipelineOrchestratorService
{
    private readonly IFileSystemService _fileSystemService;
    private readonly ICliRunnerService _cliRunnerService;
    private readonly IChatHistoryRepository _chatHistoryRepository;

    public event Action? OnPipelineProgressChanged;
    public event Action<string>? OnLogReceived;

    public List<PipelineSpecItem> CurrentSpecs { get; private set; } = new();
    public bool IsRunning { get; private set; } = false;
    public int TotalSpecs => CurrentSpecs.Count;
    public int CompletedSpecs => CurrentSpecs.Count(x => x.Status == SpecExecutionStatus.Concluido || x.Status == SpecExecutionStatus.Erro);

    public PipelineOrchestratorService(
        IFileSystemService fileSystemService,
        ICliRunnerService cliRunnerService,
        IChatHistoryRepository chatHistoryRepository)
    {
        _fileSystemService = fileSystemService;
        _cliRunnerService = cliRunnerService;
        _chatHistoryRepository = chatHistoryRepository;
    }

    public async Task IniciarEsteiraAsync(string projetoId, string repositorioAlvoPath)
    {
        if (IsRunning)
            return;

        IsRunning = true;
        CurrentSpecs.Clear();
        NotifyProgress();

        try
        {
            var files = await _fileSystemService.GetFilesAsync(repositorioAlvoPath, "spec_*.md");
            
            foreach (var file in files.OrderBy(f => f))
            {
                CurrentSpecs.Add(new PipelineSpecItem
                {
                    SpecFileName = Path.GetFileName(file),
                    SpecFilePath = file,
                    Status = SpecExecutionStatus.Pendente
                });
            }

            NotifyProgress();

            foreach (var spec in CurrentSpecs)
            {
                spec.Status = SpecExecutionStatus.Executando;
                NotifyProgress();

                var logBuilder = new StringBuilder();
                logBuilder.AppendLine($"--- INICIANDO EXECUÇÃO: {spec.SpecFileName} ---");
                
                Action<string> logAction = (logLine) =>
                {
                    logBuilder.AppendLine(logLine);
                    OnLogReceived?.Invoke(logLine);
                };

                var result = await _cliRunnerService.ExecuteAiderAsync(repositorioAlvoPath, spec.SpecFilePath, logAction);

                if (result.IsSuccess)
                {
                    spec.Status = SpecExecutionStatus.Concluido;
                }
                else
                {
                    spec.Status = SpecExecutionStatus.Erro;
                    logBuilder.AppendLine($"[FALHA] Processo encerrou com ExitCode {result.ExitCode}");
                }

                logBuilder.AppendLine($"--- FIM EXECUÇÃO: {spec.SpecFileName} ---");

                var chatLog = new ChatHistory
                {
                    ProjetoId = projetoId,
                    Role = "pipeline_log",
                    Conteudo = logBuilder.ToString(),
                    Timestamp = DateTime.UtcNow
                };

                await _chatHistoryRepository.InserirAsync(chatLog);

                NotifyProgress();
            }
        }
        finally
        {
            IsRunning = false;
            NotifyProgress();
            OnLogReceived?.Invoke("=== PIPELINE FINALIZADO ===");
        }
    }

    private void NotifyProgress()
    {
        OnPipelineProgressChanged?.Invoke();
    }
}
