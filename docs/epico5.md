# Contexto do Projeto e Restrições Arquiteturais

Você está atuando como Arquiteto de Software e Desenvolvedor Sênior .NET. Estamos na Fase Final do backend do nosso Orquestrador de IA Local SDD, construindo a Fábrica de Specs (Fragmentação) e o Modo Chat Contínuo.

- Stack Tecnológico: C# e .NET 8.

- Restrição Crítica (Parametrização e Hardware): É estritamente proibido hardcodar caminhos. Tudo deve vir via IOptions<T>. O foco é economizar Tokens do LLM local (limite de 4000).

- Dependências Prontas: Assuma que o IFileSystemService e IChatHistoryRepository (Épico 1), ILLMApiClient (Épico 3) e   WorkspaceSettings (Épico 4) já estão registrados e funcionais.

## O Que Você Deve Construir (Épico 5)

Gere o código C# para os seguintes componentes:

1. Configurações Dinâmicas (Options Pattern)

    Crie a classe ChatModeSettings:

        MaxHistoryMessagesToKeep (int, ex: 5 - Define quantas mensagens antigas do SQLite serão injetadas no contexto para não estourar a RAM).

        SystemConsultantPrompt (string - Instrução base de como a IA deve agir ao conversar sobre o projeto).

2. Aplicação: SpecFactoryService (A Fragmentação)

    Interface: ISpecFactoryService

    Responsabilidade: Executar o loop de geração de arquivos Markdown isolados por manifesto aprovado.

    Requisitos:

        Injetar ILLMApiClient, IFileSystemService, e IOptions<WorkspaceSettings>.

        Método Task<List<string>> GenerateSpecsAsync(string projetoId, string userIntent, string projectContext, List<string> approvedManifestosPaths).

        Lógica de Fragmentação: Para cada caminho em approvedManifestosPaths:

            Ler o conteúdo do manifesto do disco.

            Montar um prompt isolado contendo apenas: Intenção + Contexto do Projeto + ESTE Manifesto Específico.

            Chamar ILLMApiClient.GenerateTextAsync.

            Salvar o resultado no disco no caminho: WorkspaceSettings.BasePath / WorkspaceSettings.ProjectsDirectoryName / projetoId / Specs / spec_[NomeDoManifesto].md.

        Retornar a lista com os caminhos dos arquivos .md gerados.

3. Aplicação: ChatInteractionService (Modo Chat)

    Interface: IChatInteractionService

    Responsabilidade: Gerenciar a conversa pós-geração, mesclando o Dapper (histórico curto) e o disco (especificação atual).

    Requisitos:

        Injetar ILLMApiClient, IChatHistoryRepository, IFileSystemService, e IOptions<ChatModeSettings>.

        Método Task<string> SendProjectMessageAsync(string projetoId, string userMessage, string currentSpecPathFocus = null).

        Lógica de Gestão de Contexto:

            Gravar a userMessage no SQLite via IChatHistoryRepository (Role: "user").

            Buscar o histórico do projeto no Dapper. Pegar APENAS as últimas N mensagens (baseado em ChatModeSettings.MaxHistoryMessagesToKeep).

            Se currentSpecPathFocus não for nulo, ler o arquivo .md do disco para injetar no contexto da conversa (ex: "O usuário está com a Spec de UI aberta").

            Montar o Prompt unindo: SystemConsultantPrompt + Opcional(Conteúdo da Spec atual) + Histórico formatado + Mensagem atual.

            Chamar a IA.

            Gravar a resposta da IA no SQLite (Role: "assistant").

            Retornar a resposta para a tela.

Entregáveis Exigidos:
Imprima APENAS o código C# limpo e comentado das Classes de Option, Interfaces e Implementações (SpecFactoryService, ChatInteractionService). Demonstre no Program.cs o registro das novas Options e a injeção via AddScoped.