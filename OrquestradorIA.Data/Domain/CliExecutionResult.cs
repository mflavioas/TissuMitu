namespace OrquestradorIA.Data.Domain;

public class CliExecutionResult
{
    public int ExitCode { get; set; }
    public bool IsSuccess => ExitCode == 0;
}
