using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OrquestradorIA.Data.Domain;
using OrquestradorIA.Data.Repositories;

namespace OrquestradorIA.Data.Services;

public class XmlDocumentationScannerService : IXmlDocumentationScannerService
{
    private readonly IEmbeddingClient _embeddingClient;
    private readonly IReusoVectorRepository _reusoRepo;

    public XmlDocumentationScannerService(
        IEmbeddingClient embeddingClient,
        IReusoVectorRepository reusoRepo)
    {
        _embeddingClient = embeddingClient;
        _reusoRepo = reusoRepo;
    }

    public async Task<string> ScanXmlDocsAsync(string xmlFilePath)
    {
        try
        {
            if (!File.Exists(xmlFilePath))
            {
                throw new FileNotFoundException($"Arquivo de documentação XML não encontrado: {xmlFilePath}");
            }

            var doc = XDocument.Load(xmlFilePath);
            var members = doc.Descendants("member");
            int count = 0;

            foreach (var member in members)
            {
                var nameAttribute = member.Attribute("name")?.Value;
                var summaryNode = member.Element("summary");

                if (!string.IsNullOrEmpty(nameAttribute) && summaryNode != null)
                {
                    var summaryText = summaryNode.Value.Trim().Replace("\n", " ").Replace("\r", "");
                    
                    var textToEmbed = $"Classe: {nameAttribute}. Resumo: {summaryText}";
                    
                    var vector = await _embeddingClient.GenerateEmbeddingAsync(textToEmbed);
                    
                    if (vector != null && vector.Length > 0)
                    {
                        var reusoItem = new ReusoItem
                        {
                            Id = nameAttribute,
                            NomeClasse = nameAttribute,
                            Descricao = summaryText,
                            VetorJson = JsonSerializer.Serialize(vector)
                        };

                        await _reusoRepo.InserirOuAtualizarAsync(reusoItem);
                        count++;
                    }
                }
            }

            return $"* {count} membros documentados vetorizados a partir de {Path.GetFileName(xmlFilePath)}.";
        }
        catch (Exception ex)
        {
            return $"* **Erro ao processar {Path.GetFileName(xmlFilePath)}:** {ex.Message}";
        }
    }
}
