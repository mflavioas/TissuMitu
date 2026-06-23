using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IEmbeddingClient
{
    Task<float[]> GenerateEmbeddingAsync(string text);
}
