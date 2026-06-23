# Orquestrador Local SDD (Spec-Driven Development)

Bem-vindo ao **Orquestrador Local SDD**, uma ferramenta desenvolvida em **.NET 8** (Blazor Server + Clean Architecture) para facilitar o desenvolvimento orientado a especificações.

Este projeto visa ajudar times a automatizar a documentação e o roteamento de código gerado por IA locais, mantendo o controle rigoroso sobre arquiteturas, injeção de dependências e reutilização de componentes corporativos. Tudo processado 100% de forma local, sem depender de nuvens externas para a inteligência.

## 🚀 Principais Funcionalidades

- **Dashboard Kanban:** Gerenciamento visual de todos os projetos em andamento, desde a ideação até a conclusão.
- **Integração com LLM Local:** Utiliza clientes de IA compatíveis com OpenAI API rodando localmente (ex: LM Studio, Ollama).
- **Sistema RAG Nativo:** Busca semântica ultrarrápida usando vetores e similaridade de cosseno direto no C#, armazenando tudo no SQLite sem precisar de banco vetorial externo.
- **Gatekeeper (Validação de Plano):** Analisa o ambiente (`.csproj`, documentações XML), cruza com os manifestos internos da empresa e aprova o plano antes da geração final do código.
- **Gestão de Conhecimento (BaGet):** Permite sincronizar pacotes internos (`NuGet`/`BaGet`) e gerar manifestos técnicos usando IA para reutilização arquitetural.
- **Sala de Guerra (Workspace):** Interface estilo chat para interagir continuamente com o arquiteto virtual. Inclui histórico mantido via SQLite.
- **Visualizador Markdown Integrado:** Lê dinamicamente os manifestos `.md` gerados e permite visualizá-los diretamente no Front-end sem sair do chat.

## 🛠️ Tecnologias Utilizadas

- **C# & .NET 8**
- **Blazor Server** (Interface dinâmica e renderizada do lado do servidor)
- **Bootstrap 5** (Layout minimalista, focado e customizado manualmente)
- **Dapper & SQLite** (Micro-ORM para o repositório histórico e de projetos sem a pesada carga do EF Core)
- **Markdig** (Motor poderoso para conversão Markdown -> HTML)

## 📁 Estrutura da Solução

- `OrquestradorIA.Data/`: Biblioteca Class Library contendo todos os modelos de Domínio, interfaces de Serviços (File System, Scanner, LLM, Gatekeeper) e repositórios (Dapper).
- `Tissoft.OrquestradorLocal.Web/`: O Front-End Blazor (Web App), possuindo a Injeção de Dependências, UI Razor e integração.

## ⚙️ Configuração Inicial

1. Clone o repositório na sua máquina.
2. Certifique-se de ter o [.NET 8 SDK](https://dotnet.microsoft.com/download) instalado.
3. Configure o arquivo `appsettings.Development.json` no projeto Web com os seus diretórios locais:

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
   ```bash
   dotnet run --project Tissoft.OrquestradorLocal.Web/Tissoft.OrquestradorLocal.Web.csproj
   ```

Aproveite o Orquestrador e padronize sua governança de software corporativo localmente!
