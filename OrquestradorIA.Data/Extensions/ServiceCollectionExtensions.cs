using Microsoft.Extensions.DependencyInjection;
using OrquestradorIA.Data.Data;
using OrquestradorIA.Data.Repositories;
using OrquestradorIA.Data.Services;

namespace OrquestradorIA.Data.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Exemplo de como registrar os serviços no Program.cs de um projeto Blazor Server.
    /// 
    /// Exemplo de uso no Program.cs:
    /// 
    /// var builder = WebApplication.CreateBuilder(args);
    /// 
    /// // Configurar Settings
    /// builder.Services.Configure<OrquestradorIA.Data.Configuration.LlmSettings>(builder.Configuration.GetSection("LlmSettings"));
    /// builder.Services.Configure<OrquestradorIA.Data.Configuration.WorkspaceSettings>(builder.Configuration.GetSection("WorkspaceSettings"));
    /// builder.Services.Configure<OrquestradorIA.Data.Configuration.BaGetSettings>(builder.Configuration.GetSection("BaGetSettings"));
    /// builder.Services.Configure<OrquestradorIA.Data.Configuration.ChatModeSettings>(builder.Configuration.GetSection("ChatModeSettings"));
    /// 
    /// // Registrar serviços da Fundação de Dados
    /// builder.Services.AddOrquestradorDataServices();
    /// 
    /// var app = builder.Build();
    /// 
    /// // Inicializar Banco de Dados e Workspace na inicialização do app
    /// using (var scope = app.Services.CreateScope())
    /// {
    ///     var dbInitializer = scope.ServiceProvider.GetRequiredService<SQLiteDbInitializer>();
    ///     dbInitializer.InitializeDatabase();
    ///     
    ///     var fileSystem = scope.ServiceProvider.GetRequiredService<IFileSystemService>();
    ///     await fileSystem.InitializeWorkspaceAsync();
    /// }
    /// 
    /// app.Run();
    /// </summary>
    public static IServiceCollection AddOrquestradorDataServices(this IServiceCollection services)
    {
        // Registrar fábrica de conexões
        services.AddSingleton<IDbConnectionFactory, SqliteConnectionFactory>();

        // Registrar infraestrutura de banco de dados
        services.AddTransient<SQLiteDbInitializer>();

        // Registrar Repositórios Dapper
        services.AddScoped<IProjetoRepository, ProjetoRepository>();
        services.AddScoped<IChatHistoryRepository, ChatHistoryRepository>();
        services.AddScoped<IConfiguracaoRepository, ConfiguracaoRepository>();

        // Registrar Serviço de Configurações
        services.AddScoped<ISettingsManagerService, SettingsManagerService>();

        // Registrar Motor de Prompts Baseados em Arquivo
        services.AddSingleton<IPromptTemplateService, PromptTemplateService>();

        // Registrar Serviço de File System
        services.AddScoped<IFileSystemService, FileSystemService>();

        // Registrar Serviços do Motor de Varredura Estática
        services.AddScoped<IProjectScannerService, ProjectScannerService>();
        services.AddScoped<IXmlDocumentationScannerService, XmlDocumentationScannerService>();
        services.AddScoped<IStaticAnalyzerOrchestrator, StaticAnalyzerOrchestrator>();

        // Registrar Serviços do Motor de Inferência e Roteamento (Épico 3)
        // Cache em memória para o CopilotLlmClient
        services.AddMemoryCache();
        
        services.AddHttpClient<LocalLlmClient>();
        services.AddHttpClient<CopilotLlmClient>();
        services.AddScoped<ILLMApiClient, DynamicLlmClient>();
        
        services.AddHttpClient<IEmbeddingClient, LocalLlmClient>();
        services.AddScoped<IRoutingAgentService, RoutingAgentService>();

        // Registrar Criptografia e Autenticação OAuth
        services.AddSingleton<IEncryptionService, EncryptionService>();
        services.AddHttpClient<IGitHubAuthService, GitHubAuthService>();

        // Registrar RAG
        services.AddScoped<IReusoVectorRepository, ReusoVectorRepository>();
        services.AddScoped<ISemanticSearchService, SemanticSearchService>();

        // Registrar Serviços do Gatekeeper (Épico 4)
        services.AddHttpClient<IBaGetSyncService, BaGetSyncService>();
        services.AddScoped<IGatekeeperService, GatekeeperService>();

        // Registrar Serviços da Fase Final (Épico 5)
        services.AddScoped<ISpecFactoryService, SpecFactoryService>();
        services.AddScoped<IChatInteractionService, ChatInteractionService>();
        services.AddScoped<ICodeReviewService, CodeReviewService>();

        // Registrar Serviços de Pipeline Local (Épico 13)
        services.AddScoped<ICliRunnerService, CliRunnerService>();
        services.AddScoped<IPipelineOrchestratorService, PipelineOrchestratorService>();

        return services;
    }
}
