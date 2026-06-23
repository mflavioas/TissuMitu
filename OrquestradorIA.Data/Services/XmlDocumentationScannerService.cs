using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OrquestradorIA.Data.Services;

public class XmlDocumentationScannerService : IXmlDocumentationScannerService
{
    public Task<string> ScanXmlDocsAsync(string xmlFilePath)
    {
        try
        {
            if (!File.Exists(xmlFilePath))
            {
                throw new FileNotFoundException($"Arquivo de documentação XML não encontrado: {xmlFilePath}");
            }

            var doc = XDocument.Load(xmlFilePath);
            var members = doc.Descendants("member");

            var sb = new StringBuilder();

            foreach (var member in members)
            {
                var nameAttribute = member.Attribute("name")?.Value;
                var summaryNode = member.Element("summary");

                if (!string.IsNullOrEmpty(nameAttribute))
                {
                    var summaryText = summaryNode != null 
                        ? summaryNode.Value.Trim().Replace("\n", " ").Replace("\r", "") 
                        : "Sem documentação.";

                    sb.AppendLine($"* **[{nameAttribute}]:** {summaryText}");
                }
            }

            if (sb.Length == 0)
            {
                return Task.FromResult($"* Nenhum membro documentado encontrado em {Path.GetFileName(xmlFilePath)}.");
            }

            return Task.FromResult(sb.ToString());
        }
        catch (Exception ex)
        {
            return Task.FromResult($"* **Erro ao processar {Path.GetFileName(xmlFilePath)}:** {ex.Message}");
        }
    }
}
