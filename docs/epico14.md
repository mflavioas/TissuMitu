Contexto da Refatoração
Você atuará como Arquiteto de Software e Desenvolvedor MAUI Blazor. Como o appsettings.json é somente leitura no MAUI (Embedded Resource), precisamos de uma interface de usuário para configurar o sistema (URLs, caminhos, LLMs) e salvar essas preferências dinamicamente no nosso banco local SQLite.

    Stack: C# .NET 8 (MAUI Blazor Hybrid), SQLite + Dapper.

    Padrões: Padrão Repository (Key-Value Store) e formulários com Bootstrap 5.

O Que Você Deve Construir:

1. Infraestrutura: O Repositório de Configurações (SQLite)

    Crie a tabela genérica no SQLiteDbInitializer: CREATE TABLE IF NOT EXISTS Configuracoes (Chave TEXT PRIMARY KEY, Valor TEXT).

    Crie o repositório IConfiguracaoRepository com os métodos via Dapper:

        Task SalvarAsync(string chave, string valor) (Use INSERT OR REPLACE INTO...).

        Task<string> ObterAsync(string chave, string valorPadrao = "").

2. Aplicação: O Serviço Central de Configurações (SettingsManager)

    Crie a interface ISettingsManagerService.

    Este serviço será injetado nos demais (como o LocalLlmClient e BaGetSyncService) no lugar do antigo IOptions<T>.

    Implemente propriedades fortemente tipadas que encapsulam a leitura/escrita no repositório. Exemplo:

        Task<string> GetLlmProviderAsync() -> lê a chave "Llm_Provider".

        Task<string> GetBaGetUrlAsync() -> lê a chave "BaGet_Url".

        Task<string> GetWorkspacePathAsync() -> lê a chave "Workspace_Path".

3. UI Blazor: O Painel de Configurações (ConfiguracoesView.razor)

    Rota: /configuracoes

    Adicione o link para esta tela no NavMenu.razor (ícone de engrenagem).

    UI (Bootstrap 5 Nav/Tabs): Organize a tela usando abas para não sobrecarregar a visão:

        Aba 1: 🧠 Motor de IA:

            <select> para o Provider (Ollama, LMStudio).

            <input> para URL Base (ex: http://localhost:1234/v1).

            <input> para o Nome do Modelo (ex: phi3).

            <input> para o Nome do Modelo de Embeddings (ex: nomic-embed-text).

        Aba 2: 📁 File System & CLI:

            <input> para o Diretório Base (ex: C:\WorkspaceIA).

            <input> para o Executável do Aider/CLI (ex: aider).

        Aba 3: 📦 Integrações:

            <input> para a URL do Servidor BaGet.

    Lógica de Estado (@code):

        No OnInitializedAsync, carregue todos os valores atuais chamando os métodos de leitura do ISettingsManagerService e preencha o formulário.

        Crie um botão "Salvar Configurações" no rodapé da página. Ao clicar, faça um loop ou chame os métodos de escrita do serviço para gravar as novas chaves no SQLite e exiba um alerta de sucesso (alert-success).

Entregáveis Exigidos:
O código do IConfiguracaoRepository com o Dapper para Key-Value, o ISettingsManagerService mapeando as chaves essenciais do sistema, e o componente visual ConfiguracoesView.razor utilizando as abas do Bootstrap 5. Exiba também a substituição no código de onde injetávamos IOptions para injetar este novo serviço (ex: no LocalLlmClient).
Atualizaçao da documentação readme.md com estas novas funcionalidades.
Ao final comite os dados 