# Status Report: Documentação vs Implementação

Abaixo está o mapeamento detalhado da situação atual do projeto em relação a todos os arquivos de especificação encontrados no diretório `/docs`. A análise leva em consideração a remoção do projeto Desktop (conforme solicitado, migrando e adaptando as responsabilidades para a versão Web).

## 🟢 Concluídos (Done)

A maior parte da fundação, serviços e UI já foi implementada no projeto Web (`Tissoft.OrquestradorLocal.Web`) e na camada de dados (`OrquestradorIA.Data`).

| Documento | Funcionalidade Principal | Status | Observações da Implementação |
|---|---|---|---|
| **epico1.md** | Infraestrutura Base | **Done** | `FileSystemService`, Dapper, SQLite e `ChatHistoryRepository` estão criados e injetados corretamente. |
| **epico2.md** | Varredura Estática | **Done** | `XmlDocumentationScannerService` e varredura nativa implementada. |
| **epico3.md** | Configurações LLM | **Done** | Configurações padronizadas e `LocalLlmClient` criado implementando `ILLMApiClient`. |
| **epico4.md** | Gatekeeper e BaGet | **Done** | `BaGetSyncService` e mapeamento de configurações `WorkspaceSettings` implementados. |
| **epico5.md** | Fábrica de Specs | **Done** | `SpecFactoryService` implementado. |
| **epico6.md** | Criação UI Blazor Web | **Done** | O projeto `Tissoft.OrquestradorLocal.Web` foi estabelecido. |
| **epico7.md** | Home (Kanban) | **Done** | `Home.razor` exibe os projetos e atua como porta de entrada. |
| **epico8.md** | Gatekeeper UI | **Done** | O componente `GatekeeperPanel.razor` está integrado na tela de Workspace. |
| **epico9.md** | Visualizador de Specs | **Done** | `MarkdownViewerOffcanvas.razor` implementado e funcionando com o pacote Markdig. |
| **epico10.md** | Gestão de Pacotes | **Done** | Tela `GestaoPacotes.razor` implementada e integrada aos serviços de IA e BaGet. |
| **epico13.md** | Pipeline Local | **Done** | `CliRunnerService` e `PipelineOrchestratorService` implementados para processamento sequencial. |
| **epico14.md** | Config. Dinâmicas | **Done** | `ISettingsManagerService` persistindo chaves no SQLite. |
| **epico15.md** | Gestão de Prompts | **Done** | `IPromptTemplateService` criado, removendo hardcodes de prompts. |
| **refat01.md** | Sistema RAG (Vetores) | **Done** | Banco persistindo vetores e cálculo de similaridade cosseno criados (`ReusoVectorRepository`). |
| **refat03.md** | Loop Reverso QA | **Done** | Observabilidade de Tokens e `CodeReviewService` implementados. |
| **refat04.md** | ROI e Telemetria | **Done** | Queries otimizadas no Dapper retornando `ProjetoTelemetriaDto` para o Dashboard Kanban. |
| **ux_ui_specification.md** | Padrões de Design | **Done** | Aplicado globalmente no Blazor com Bootstrap 5. |

---

## 🟡 Cancelados / Obsoletos (Devido à Refatoração)

| Documento | Funcionalidade Principal | Status | Observações da Implementação |
|---|---|---|---|
| **refat02.md** | Migração MAUI Desktop | **Obsoleto** | Como o projeto Desktop foi descontinuado em favor da plataforma Web, este documento não tem mais validade executável. Todas as premissas estruturais (Injeção de dependências e UI híbrida) foram integralmente assumidas pelo projeto `Tissoft.OrquestradorLocal.Web`. |

---

## 🔴 Pendentes (Pendent)

Encontramos implementações que foram planejadas e iniciadas, mas ainda faltam componentes para fechar o ciclo completamente.

| Documento | Funcionalidade Principal | Status | Observações da Implementação |
|---|---|---|---|
| **implementation_plan.md** | Copilot e Segurança OAuth | **Pendente** | Os alicerces de segurança foram criados (`GitHubAuthService` e `EncryptionService`), no entanto, o **`CopilotLlmClient`** (a classe que de fato consome a API do GitHub Copilot realizando cache e rate limit) **não existe na base de código**. |

### 📋 Próximos Passos Sugeridos
1. Desenvolver a classe `CopilotLlmClient.cs` estendendo `ILLMApiClient` conforme proposto no `implementation_plan.md`.
2. Incluir a rotina na UI (provavelmente em `ConfiguracoesView.razor`) que permita ao usuário selecionar qual LLM Client utilizar dinamicamente: `LocalLlmClient` ou `CopilotLlmClient`.
