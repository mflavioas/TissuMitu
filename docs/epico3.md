# Contexto do Projeto e Restrições Arquiteturais

Você está atuando como Arquiteto de Software e Desenvolvedor Sênior .NET. Estamos na Fase 1 da construção do nosso Orquestrador de IA Local para Spec-Driven Development (SDD), desenvolvendo o Motor de Inferência e Roteamento.

- Stack Tecnológico: C# e .NET 8 (Blazor Server).

- Restrição Crítica: É ESTRITAMENTE PROIBIDO o uso de pacotes NuGet de terceiros (como RestSharp, Newtonsoft.Json, ou SDKs prontos de IA). Utilize APENAS System.Net.Http, System.Text.Json e Microsoft.Extensions.Options.

- Dependências Prontas: Assuma que os serviços IProjectScannerService e IXmlDocumentationScannerService (que geram as strings de contexto do ambiente) já existem.

## O Que Você Deve Construir (Épico 3)
Gere o código C# para os seguintes componentes:

1. Configuração (Options Pattern)

- Crie uma classe LlmSettings para mapear o appsettings.json.

- Propriedades Exigidas: Provider (string: "Ollama" ou "LMStudio"), BaseUrl (string), ModelName (string), UseThink (bool), Temperature (double).

- Exemplo mental do JSON esperado:
    "LlmSettings": { "Provider": "LMStudio", "BaseUrl": "http://localhost:1234/v1/chat/completions", "ModelName": "phi3", "UseThink": true, "Temperature": 0.3 }

2. Infraestrutura: Interface Agnóstica

- Interface: ILLMApiClient

- Responsabilidade: Contrato único para comunicação com qualquer LLM.

- Método: Task<string> GenerateTextAsync(string systemPrompt, string userPrompt, bool requireJsonFormat = false)

3. Infraestrutura: Implementação Híbrida (LocalLlmClient)

- Implemente a ILLMApiClient na classe LocalLlmClient.

- Injetar HttpClient e IOptions<LlmSettings>.

- Lógica de Roteamento Interno (Agnóstico):

    - O método deve ler a configuração Provider em runtime.

    - Se Provider == "Ollama":

        - Montar o payload no padrão Ollama: {"model": ModelName, "prompt": [systemPrompt + userPrompt concatenados], "stream": false, "format": (requireJsonFormat ? "json" : null), "options": {"temperature": Temperature}}.

        - Desserializar o retorno extraindo a propriedade "response".

    - Se Provider == "LMStudio" (Padrão OpenAI Compatible):

        - Montar o payload: {"model": ModelName, "messages": [{"role":"system", "content": systemPrompt}, {"role":"user", "content": userPrompt}], "temperature": Temperature, "response_format": (requireJsonFormat ? {"type": "json_object"} : null)}.

        - Desserializar o retorno extraindo choices[0].message.content.

    - Nota sobre o UseThink: Se UseThink for true, adicione a instrução de pensar passo a passo no final do systemPrompt antes de enviar.

4. Orquestração/Domínio: RoutingAgentService

- Interface: IRoutingAgentService

- Responsabilidade: Atuar como o "Roteador" (Fase 1 do pipeline).

- Requisitos:

    - Injetar o ILLMApiClient.

    - Método Task<RoutingResult> EvaluateIntentAsync(string userIntent, string projectContextMarkdown, string reuseCatalogMarkdown, string manifestCatalogMarkdown).

    - O método deve construir um systemPrompt instruindo a IA a atuar como um Arquiteto Roteador, ler os catálogos e retornar ESTRITAMENTE um JSON identificando as ferramentas necessárias.

    - Chamar ILLMApiClient.GenerateTextAsync passando requireJsonFormat = true.

    - Criar o record RoutingResult (com as listas de manifestos) e desserializar a string retornada pela IA para este objeto.

Entregáveis Exigidos:
Imprima APENAS o código C# limpo e comentado: a classe de Settings, a Interface de API, a Implementação do Client (com as duas lógicas de formatação), o Serviço de Roteamento (com o DTO de retorno) e mostre como registrar isso no Program.cs (Configure<LlmSettings>, AddHttpClient, AddScoped).