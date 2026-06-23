namespace OrquestradorIA.Data.Domain;

public record LlmExecutionResult(
    string TextoResposta, 
    int PromptTokens, 
    int CompletionTokens, 
    int TotalTokens, 
    long TempoExecucaoMs
);
