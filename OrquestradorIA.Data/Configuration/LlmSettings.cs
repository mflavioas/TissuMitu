namespace OrquestradorIA.Data.Configuration;

public class LlmSettings
{
    public string Provider { get; set; } = "LMStudio";
    public string BaseUrl { get; set; } = "http://localhost:1234/v1/chat/completions";
    public string ModelName { get; set; } = "phi3";
    public string EmbeddingModelName { get; set; } = "nomic-embed-text";
    public bool UseThink { get; set; } = true;
    public double Temperature { get; set; } = 0.3;
}
