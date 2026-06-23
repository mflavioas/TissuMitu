using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface ILLMApiClient
{
    Task<string> GenerateTextAsync(string systemPrompt, string userPrompt, bool requireJsonFormat = false);
}
