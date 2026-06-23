Contexto da Refatoração
Você atuará como Engenheiro de DevOps e Arquiteto .NET Sênior. Vamos migrar o modelo de hospedagem do nosso projeto de Blazor Server para .NET MAUI Blazor Hybrid no .NET 8. O objetivo é eliminar a dependência de WebSockets (SignalR) e transformar o Orquestrador em um aplicativo desktop nativo para Windows, mantendo todos os componentes Razor e serviços de backend intactos.

    Plataforma Alvo: Windows 11 (net8.0-windows10.0.19041.0).

    Restrição: Todo o ecossistema de injeção de dependência, Dapper, SQLite e serviços criados nos épicos anteriores deve ser reaproveitado no novo contêiner híbrido.

O Que Você Deve Construir:

1. Criação do Novo Projeto Desktop (CLI)

    Forneça os comandos dotnet CLI exatos para:

        Criar um novo projeto do tipo .NET MAUI Blazor Hybrid chamado Tissoft.OrquestradorLocal.Desktop.

        Adicionar este novo projeto à solução .sln existente.

2. Estrutura de Inicialização: MauiProgram.cs

    Substitua o conceito do Program.cs pelo MauiProgram.cs nativo do MAUI.

    Gere o código do método CreateMauiApp() configurando:

        builder.UseMauiApp<App>()

        builder.Services.AddMauiBlazorWebView();

        Ativar o Developer Tools para ambiente de Debug (builder.Services.AddBlazorWebViewDeveloperTools();).

    Injeção de Dependências Legadas: Demonstre como registrar os nossos serviços de infraestrutura (IFileSystemService, ILLMApiClient, ISemanticSearchService, Repositórios Dapper) dentro do IServiceCollection do MAUI.

3. Casca Nativa da Aplicação: MainPage.xaml e MainPage.xaml.cs

    Gere o código XAML da MainPage.xaml configurando o componente <BlazorWebView>.

    O BlazorWebView deve apontar o HostPage para wwwroot/index.html e possuir a tag <BlazorWebView.RootComponents> mapeando o componente raiz <Routes /> ou <App /> do Blazor.

    No code-behind (MainPage.xaml.cs), configure o redimensionamento padrão da janela do Windows para que o app já abra em uma resolução confortável de desktop (ex: 1280x800).

4. Adaptação do Carregamento do appsettings.json no MAUI

    No .NET MAUI, o appsettings.json não fica na raiz do servidor web. Ele deve ser adicionado como um recurso embutido (EmbeddedResource) ou copiado para a pasta de assets do app.

    Forneça o código C# necessário para ler o appsettings.json usando Assembly.GetExecutingAssembly().GetManifestResourceStream e plugá-lo no ConfigurationBuilder do MAUI para alimentar nossas classes de Options (LlmSettings, WorkspaceSettings, etc).

Entregáveis Exigidos:
Imprima os comandos de terminal, a estrutura de arquivos modificada, o código limpo do MauiProgram.cs com a carga de configurações e DI, e o arquivo MainPage.xaml.