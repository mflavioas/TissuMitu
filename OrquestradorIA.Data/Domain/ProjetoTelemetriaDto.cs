namespace OrquestradorIA.Data.Domain;

public record ProjetoTelemetriaDto(
    Projeto Projeto,
    int TotalTokensConsumidos,
    long TempoTotalProcessamentoIAs,
    int QuantidadeInteracoes
);
