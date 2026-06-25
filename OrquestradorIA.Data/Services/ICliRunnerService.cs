using System;
using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public interface ICliRunnerService
{
    Task<CliExecutionResult> ExecuteAiderAsync(string workingDirectory, string specFilePath, Action<string> onLogReceived);
}
