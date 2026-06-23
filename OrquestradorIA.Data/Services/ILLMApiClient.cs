using System.Threading.Tasks;
using OrquestradorIA.Data.Domain;

namespace OrquestradorIA.Data.Services;

public interface ILLMApiClient
{
    Task<LlmExecutionResult> GenerateTextAsync(string systemPrompt, string userPrompt, bool requireJsonFormat = false);
}
