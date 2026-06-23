using System;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using OrquestradorIA.Data.Repositories;

namespace OrquestradorIA.Data.Services;

public class SemanticSearchService : ISemanticSearchService
{
    private readonly IEmbeddingClient _embeddingClient;
    private readonly IReusoVectorRepository _reusoRepo;

    public SemanticSearchService(
        IEmbeddingClient embeddingClient,
        IReusoVectorRepository reusoRepo)
    {
        _embeddingClient = embeddingClient;
        _reusoRepo = reusoRepo;
    }

    public async Task<string> BuscarContextoRelevanteAsync(string userIntent, int maxItems = 5)
    {
        var intentVector = await _embeddingClient.GenerateEmbeddingAsync(userIntent);
        if (intentVector == null || intentVector.Length == 0)
        {
            return "Nenhum contexto encontrado (falha ao gerar embedding da intenção).";
        }

        var allItems = await _reusoRepo.ObterTodosAsync();

        var rankedItems = allItems
            .Select(item =>
            {
                var itemVector = JsonSerializer.Deserialize<float[]>(item.VetorJson);
                var similarity = itemVector != null ? CalculateCosineSimilarity(intentVector, itemVector) : 0f;
                return new { Item = item, Similarity = similarity };
            })
            .OrderByDescending(x => x.Similarity)
            .Take(maxItems)
            .ToList();

        if (rankedItems.Count == 0)
        {
            return "Nenhum contexto relevante encontrado na base.";
        }

        var sb = new StringBuilder();
        sb.AppendLine("### Contexto Relevante de Reúso");
        sb.AppendLine();
        foreach (var ranked in rankedItems)
        {
            sb.AppendLine($"- **Classe:** {ranked.Item.NomeClasse}");
            sb.AppendLine($"  **Descrição:** {ranked.Item.Descricao}");
            sb.AppendLine($"  *(Similaridade: {ranked.Similarity:F4})*");
            sb.AppendLine();
        }

        return sb.ToString().TrimEnd();
    }

    private float CalculateCosineSimilarity(float[] v1, float[] v2)
    {
        if (v1.Length != v2.Length)
            throw new ArgumentException("Os vetores devem ter o mesmo tamanho");

        int length = v1.Length;
        int vectorSize = Vector<float>.Count;
        int i = 0;

        float dotProduct = 0f;
        float magnitudeV1 = 0f;
        float magnitudeV2 = 0f;

        if (Vector.IsHardwareAccelerated && length >= vectorSize)
        {
            Vector<float> dotVector = Vector<float>.Zero;
            Vector<float> mag1Vector = Vector<float>.Zero;
            Vector<float> mag2Vector = Vector<float>.Zero;

            for (; i <= length - vectorSize; i += vectorSize)
            {
                var va = new Vector<float>(v1, i);
                var vb = new Vector<float>(v2, i);

                dotVector += va * vb;
                mag1Vector += va * va;
                mag2Vector += vb * vb;
            }

            dotProduct += Vector.Dot(dotVector, Vector<float>.One);
            magnitudeV1 += Vector.Dot(mag1Vector, Vector<float>.One);
            magnitudeV2 += Vector.Dot(mag2Vector, Vector<float>.One);
        }

        for (; i < length; i++)
        {
            dotProduct += v1[i] * v2[i];
            magnitudeV1 += v1[i] * v1[i];
            magnitudeV2 += v2[i] * v2[i];
        }

        if (magnitudeV1 == 0 || magnitudeV2 == 0)
            return 0;

        return dotProduct / (MathF.Sqrt(magnitudeV1) * MathF.Sqrt(magnitudeV2));
    }
}
