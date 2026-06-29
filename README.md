# Orquestrador Local SDD (Spec-Driven Development)

Bem-vindo ao **Orquestrador Local SDD**, uma ferramenta desenvolvida em **.NET 8** (ASP.NET Core Blazor + Clean Architecture) para facilitar o desenvolvimento orientado a especificações.

Este projeto visa ajudar times a automatizar a documentação e o roteamento de código gerado por IA locais, mantendo o controle rigoroso sobre arquiteturas, injeção de dependências e reutilização de componentes corporativos. Tudo processado de forma local, sem depender de nuvens externas para a inteligência.

## 🚀 Principais Funcionalidades

- **Dashboard Kanban:** Gerenciamento visual de todos os projetos em andamento, desde a ideação até a conclusão.
- **Integração Multi-LLM Segura:** Suporte a modelos locais (LM Studio, Ollama) e **Nuvem Corporativa (GitHub Copilot Enterprise)**. Utiliza arquitetura BFF (Backend for Frontend) com *Device Flow OAuth* e criptografia DPAPI/AES para proteger tokens corporativos no banco de dados local.
- **Sistema RAG Nativo:** Busca semântica ultrarrápida usando vetores e similaridade de cosseno direto no C#, armazenando tudo no SQLite sem precisar de banco vetorial externo.
- **Gatekeeper (Validação de Plano):** Analisa o ambiente (`.csproj`, documentações XML), cruza com os manifestos internos da empresa e aprova o plano antes da geração final do código.
- **Gestão de Conhecimento (BaGet):** Permite sincronizar pacotes internos (`NuGet`/`BaGet`) e gerar manifestos técnicos usando IA para reutilização arquitetural.
- **Sala de Guerra (Workspace):** Interface estilo chat para interagir continuamente com o arquiteto virtual. Inclui histórico mantido via SQLite.
- **Visualizador Markdown Integrado:** Lê dinamicamente os manifestos `.md` gerados e permite visualizá-los diretamente no Front-end sem sair do chat.
- **Observabilidade de LLMs:** Rastreamento em tempo real do tempo de execução e consumo exato de tokens (Prompt vs Completion) de cada requisição diretamente no SQLite.
- **Loop Reverso de QA:** Ferramenta integrada de auditoria automatizada que permite ao desenvolvedor validar o código-fonte final contra as especificações `.md` geradas, recebendo feedback rigoroso do Arquiteto Virtual sobre coesão, Clean Architecture e cumprimento de escopo.
- **Cálculo de ROI (Home Kanban):** Telemetria executiva no painel de projetos calculando o Retorno sobre o Investimento, exibindo estimativas de Tempo Humano Poupado usando o consumo de tokens.
- **Pipeline de Execução Local (Esteira):** Integração com CLI de IA (ex: Aider) para codificar automaticamente o projeto lendo as especificações (`.md`) geradas de forma sequencial. Inclui painel de progresso Blazor com terminal virtual para logs em tempo real e auditoria completa no banco SQLite.
- **Configurações Dinâmicas:** Tela de gerência e repositório centralizado no banco SQLite (`/configuracoes`) que permite modificar provedores de IA, URLs e executáveis em tempo real sem alterar binários ou arquivos de propriedade (.json).
- **Motor de Prompts Dinâmico (File-Based Templates):** Desacoplamento total das instruções da IA do código C#. Os prompts ("System Prompts") são lidos em tempo de execução a partir de arquivos Markdown locais, suportando hot-reload, interpolação nativa e mecanismo *failsafe* de auto-cura.

## 🛠️ Tecnologias Utilizadas

- **C# & .NET 8**
- **ASP.NET Core Blazor** (Aplicativo Web SPA)
- **Bootstrap 5** (Layout minimalista, focado e customizado manualmente)
- **Dapper & SQLite** (Micro-ORM para o repositório histórico e de projetos sem a pesada carga do EF Core)
- **Markdig** (Motor poderoso para conversão Markdown -> HTML)

## 📁 Estrutura da Solução

- `OrquestradorIA.Data/`: Biblioteca Class Library contendo todos os modelos de Domínio, interfaces de Serviços (File System, Scanner, LLM, Gatekeeper) e repositórios (Dapper).
- `Tissoft.OrquestradorLocal.Web/`: O Front-End principal em Blazor, possuindo a Injeção de Dependências, componentes UI e painéis do orquestrador.

## ⚙️ Configuração Inicial

1. Clone o repositório na sua máquina.
2. Certifique-se de ter o [.NET 8 SDK](https://dotnet.microsoft.com/download) instalado.
3. As configurações agora são feitas em tempo real pela tela de Configurações no navegador (salvas no banco), mas o appsettings padrão baseia-se em:

```json
{
  "LlmSettings": {
    "Provider": "LMStudio",
    "BaseUrl": "http://localhost:1234/v1",
    "ModelName": "local-model",
    "EmbeddingModelName": "nomic-embed-text"
  },
  "WorkspaceSettings": {
    "BasePath": "C:\\WorkspaceIA"
  }
}

```

4. Na raiz da solução, execute:
   ```bash
   dotnet build
   ```
5. Para rodar a aplicação:
   Abra a solução no Visual Studio e execute o projeto `Tissoft.OrquestradorLocal.Web` ou use o CLI:
   ```bash
   cd Tissoft.OrquestradorLocal.Web
   dotnet run
   ```

Aproveite o Orquestrador e padronize sua governança de software corporativo localmente!
