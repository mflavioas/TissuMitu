namespace OrquestradorIA.Data.Domain;

public enum SpecExecutionStatus
{
    Pendente,
    Executando,
    Concluido,
    Erro
}

public class PipelineSpecItem
{
    public string SpecFileName { get; set; } = string.Empty;
    public string SpecFilePath { get; set; } = string.Empty;
    public SpecExecutionStatus Status { get; set; } = SpecExecutionStatus.Pendente;
}
