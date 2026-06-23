# Contexto do Projeto e Restrições Arquiteturais

Você está atuando como Arquiteto de Software e Desenvolvedor Sênior .NET. Estamos na Fase 2 do nosso Orquestrador de IA Local SDD, construindo o Gatekeeper e Sincronizador de Conhecimento (BaGet).

- Stack Tecnológico: C# e .NET 8 (Blazor Server).

- Restrição Crítica (Parametrização): É ABSOLUTAMENTE PROIBIDO hardcodar caminhos de diretórios (como C:\WorkspaceIA) ou URLs de APIs no código. Tudo deve ser injetado via IOptions<T>.

- Dependências Prontas: Assuma que o IFileSystemService (Épico 1) e os records RoutingResult (Épico 3) já existem.

## O Que Você Deve Construir (Épico 4)

Gere o código C# para os seguintes componentes:

1. Configurações Dinâmicas (Options Pattern)

    Crie a classe WorkspaceSettings:

        BasePath (string, ex: "C:\WorkspaceIA")

        ManifestsDirectoryName (string, ex: "Manifestos")

        ProjectsDirectoryName (string, ex: "Projetos")

    Crie a classe BaGetSettings:

        ServerUrl (string, ex: "http://meu-baget-local:5000")

        PackagePrefix (string, ex: "Tissoft" - usado para filtrar pacotes proprietários).

2. Infraestrutura: BaGetSyncService (O Passo 0)

    Interface: IBaGetSyncService

    Responsabilidade: Consultar a API V3 do NuGet no servidor BaGet privado para listar pacotes proprietários.

    Requisitos:

        Injetar HttpClient e IOptions<BaGetSettings>.

        Método Task<List<string>> GetProprietaryPackagesAsync().

        Fazer um GET para [ServerUrl]/v3/query?q=[PackagePrefix].

        Desserializar o JSON de resposta nativo do NuGet V3 (objeto contendo um array data, onde cada item possui uma propriedade id com o nome do pacote).

        Retornar a lista de nomes dos pacotes encontrados. Tratamento de exceção essencial caso o servidor BaGet esteja offline.

3. Domínio/Aplicação: GatekeeperService (O Crivo)

    Interface: IGatekeeperService

    Responsabilidade: Receber o plano da IA (RoutingResult), cruzar com o disco e com a lista de pacotes, gerando o "Plano de Voo" com os semáforos de validação.

    Requisitos:

        Injetar IOptions<WorkspaceSettings> e a interface de leitura do disco (IFileSystemService).

        Crie um record/DTO GatekeeperValidationResult contendo três listas: ManifestosValidados (strings, 🟢 OK), OportunidadesReuso (strings, 🟡 Reuso), e LacunasEncontradas (strings, 🔴 Faltantes).

        Método Task<GatekeeperValidationResult> ValidatePlanAsync(RoutingResult plan, List<string> currentProjectNugets, List<string> proprietaryPackages).

        Lógica de Negócio (Validação de Disco): Para cada manifesto listado no RoutingResult, usar o IFileSystemService para verificar fisicamente se o arquivo .md existe no caminho montado combinando WorkspaceSettings.BasePath + WorkspaceSettings.ManifestsDirectoryName. Se existir, vai para ManifestosValidados; se não, vai para LacunasEncontradas.

        Lógica de Negócio (Pacotes Órfãos): Interceptar a intersecção entre currentProjectNugets (os do projeto atual) e proprietaryPackages (os do BaGet). Se um pacote proprietário estiver em uso no projeto, mas não houver um Manifesto correspondente já validado, adicionar uma mensagem customizada na lista de LacunasEncontradas (ex: "Pacote {Nome} em uso sem manifesto documentado").

Entregáveis Exigidos:
Imprima APENAS o código C# limpo e comentado das classes de Configuração (WorkspaceSettings, BaGetSettings), das Interfaces, das Implementações (BaGetSyncService, GatekeeperService) e do DTO de validação. Mostre como registrar as Options via builder.Services.Configure<T> no Program.cs.