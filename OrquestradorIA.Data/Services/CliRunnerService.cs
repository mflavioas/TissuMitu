using System;
using System.Diagnostics;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public class CliRunnerService : ICliRunnerService
{
    private readonly ISettingsManagerService _settingsManager;

    public CliRunnerService(ISettingsManagerService settingsManager)
    {
        _settingsManager = settingsManager;
    }

    public async Task<CliExecutionResult> ExecuteAiderAsync(string workingDirectory, string specFilePath, Action<string> onLogReceived)
    {
        // Comando cmd.exe /c ajudar ou usar o binário 'aider' diretamente se estiver no PATH.
        // Vou usar cmd.exe /c aider no Windows ou apenas aider no Linux/Mac
        var aiderExecutable = await _settingsManager.GetAiderExecutableAsync();
        
        var isWindows = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);
        var fileName = isWindows ? "cmd.exe" : aiderExecutable;
        var arguments = isWindows ? $"/c {aiderExecutable} --message-file \"{specFilePath}\"" : $"--message-file \"{specFilePath}\"";

        var processStartInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = processStartInfo };

        process.OutputDataReceived += (sender, e) =>
        {
            if (e.Data != null)
                onLogReceived(e.Data);
        };

        process.ErrorDataReceived += (sender, e) =>
        {
            if (e.Data != null)
                onLogReceived($"[ERROR] {e.Data}");
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync();

        return new CliExecutionResult
        {
            ExitCode = process.ExitCode
        };
    }
}
