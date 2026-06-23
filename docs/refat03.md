Contexto da Refatoração
Você atuará como Arquiteto de Software e Engenheiro de Qualidade (QA). Precisamos evoluir a nossa ferramenta para incluir Observabilidade (tempo de execução e consumo de tokens do LLM) e o "Loop Reverso de QA", onde a IA audita o código C# recém-escrito pelo desenvolvedor contra a especificação Markdown gerada.

    Stack: C# e .NET 8.

    Padrões Exigidos: Clean Architecture, SOLID e alta coesão.

O Que Você Deve Construir:

1. Observabilidade: Modelagem e Banco de Dados

    Atualize o record ChatHistory: adicione as propriedades TempoExecucaoMs (long), PromptTokens (int), CompletionTokens (int) e TotalTokens (int). Permita valores nulos, pois as mensagens do usuário não consomem tokens diretamente na inserção.

    Modifique o SQLiteDbInitializer para incluir essas colunas no CREATE TABLE do ChatHistory via Dapper (ou crie um comando ALTER TABLE ADD COLUMN com try/catch para auto-migrar o banco existente).

    Atualize o IChatHistoryRepository.InserirAsync para persistir esses novos dados.

2. Refatoração do ILLMApiClient (Captura de Métricas)

    Crie um novo record LlmExecutionResult(string TextoResposta, int PromptTokens, int CompletionTokens, int TotalTokens, long TempoExecucaoMs).

    Altere a assinatura de ILLMApiClient.GenerateTextAsync para retornar Task<LlmExecutionResult>.

    No LocalLlmClient, envolva a chamada HTTP com um Stopwatch para capturar os milissegundos totais.

    Extração de Tokens: Ao desserializar o JSON de resposta da API (tanto no padrão Ollama quanto no padrão LM Studio/OpenAI), extraia o bloco de estatísticas nativo (usage ou prompt_eval_count/eval_count) e popule o objeto de retorno.

    Atualize todos os serviços que chamavam esse método (RoutingAgentService, SpecFactoryService, ChatInteractionService) para acessar a propriedade .TextoResposta e gravar as métricas no Dapper.

3. O Novo Serviço: ICodeReviewService (Loop Reverso de QA)

    Responsabilidade: Auditar se o desenvolvedor cumpriu a especificação e respeitou boas práticas (Clean Architecture, SOLID, etc).

    Crie a interface ICodeReviewService e sua implementação.

    Injetar ILLMApiClient, IFileSystemService.

    Método: Task<string> ReviewCodeAgainstSpecAsync(string codeFilePath, string specFilePath)

    Lógica:

        Ler o conteúdo do arquivo de código (ex: MeuServico.cs) via IFileSystemService.

        Ler o conteúdo da especificação (ex: spec_ui.md ou spec_database.md).

        Montar um prompt rigoroso de QA: "Você é um Arquiteto e Revisor de Código Sênior. Sua tarefa é garantir que o desenvolvedor seguiu a especificação e manteve os padrões de Clean Architecture e SOLID. Leia a Especificação a seguir e compare com o Código Implementado. Aponte divergências, falhas de acoplamento ou falta de cumprimento dos critérios de aceite. Seja direto. Termine com o veredito: [APROVADO] ou [REPROVADO]."

        Executar via ILLMApiClient.

        Retornar a string de análise (e registrar as métricas na tabela ChatHistory com uma Role específica, ex: system_qa).

4. UI Updates (Blazor)

    No componente de chat (ProjetoWorkspace.razor), exiba as métricas de tempo e tokens como um texto minúsculo e discreto (ex: classe text-muted small) logo abaixo dos balões de resposta da IA. Exemplo: ⏱️ 4.2s | 🪙 Tokens: 1250 / 840 (Total: 2090).

    Adicione um novo botão no cabeçalho: "Auditar Arquivo Fonte". Ao clicar, o sistema deve abrir um pequeno painel pedindo o caminho local do arquivo .cs e selecionando qual .md do projeto será a base da comparação para disparar o ReviewCodeAgainstSpecAsync.

Entregáveis Exigidos:
O código do novo DTO LlmExecutionResult, as refatorações do LLM Client e Repositório Dapper, a implementação completa do ICodeReviewService, e o snippet C#/Razor mostrando como exibir as métricas nos balões de chat.
Atualizaçao da documentação readme.md com estas novas funcionalidades.