using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public interface IPromptTemplateService
{
    /// <summary>
    /// Lê o arquivo de prompt do disco e substitui as chaves {{Parametro}} pelos valores correspondentes.
    /// Caso o arquivo não exista no disco, o serviço cria o arquivo contendo o fallbackPrompt e prossegue com a leitura.
    /// </summary>
    /// <param name="promptFileName">Nome do arquivo. Ex: RoutingAgentPrompt.md</param>
    /// <param name="parameters">Dicionário de chaves e valores a serem substituídos no template.</param>
    /// <param name="fallbackPrompt">Prompt padrão hardcoded caso o arquivo não seja encontrado.</param>
    /// <returns>O prompt final formatado e pronto para envio a LLM.</returns>
    Task<string> BuildPromptAsync(string promptFileName, Dictionary<string, string> parameters, string fallbackPrompt);
}
