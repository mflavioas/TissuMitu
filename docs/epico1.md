# Contexto do Projeto e Restrições Arquiteturais

Você está atuando como Arquiteto de Software e Desenvolvedor Sênior .NET. O objetivo é construir a fundação de dados para um Orquestrador de IA Local focado em Spec-Driven Development (SDD).

- Stack Tecnológico Exigido: C# e .NET 8.

- Ambiente: Windows 11 Pro. Limitação estrita de RAM (16GB) e processamento (i5).

- Persistência de Arquivos: Sistema de Arquivos (File System) nativo via System.IO.

- Persistência Relacional (Estado): SQLite.

- Micro-ORM Exigido: Dapper. É ESTRITAMENTE PROIBIDO o uso de Entity Framework Core.

- Padrões: Clean Architecture, Injeção de Dependência nativa (IServiceCollection) e métodos assíncronos (async/await).
    
- Nunca deixe connectionString, URLs, Chaves, Senhas em Codigo HardCoded, use sempre configurações appSettings e Injeção de Dependência

---

## O Que Você Deve Construir (Fase 1: Fundação de Dados e Estado)

Gere o código C# completo para as seguintes implementações:

1. Infraestrutura de Arquivos: FileSystemService

  - Interface: IFileSystemService

  - Responsabilidade: Manipular a estrutura física de pastas do workspace no Windows e ler/gravar textos.

  - Requisitos:

    - Definir um caminho base configurável: C:\WorkspaceIA.

    - Método Task InitializeWorkspaceAsync(): Deve garantir a criação das pastas C:\WorkspaceIA\Projetos e C:\WorkspaceIA\Manifestos caso não existam.

    - Métodos CRUD básicos: Task WriteTextAsync(string path, string content), Task<string> ReadTextAsync(string path).

    - Método de Append para JSONL: Task AppendLineAsync(string path, string line) (vital para o nosso auto-save contínuo de logs sem sobrescrever o arquivo inteiro).

---

2. Entidades de Domínio (Gerenciais)

  - Crie os records ou classes anêmicas para mapear o banco de dados:

    - Projeto: Id (string/Guid), Nome (string), Status (string), DataCriacao (DateTime).

    - ChatHistory: Id (string/Guid), ProjetoId (string), Role (string - ex: 'user', 'assistant'), Conteudo (string), Timestamp (DateTime).

---

3. Infraestrutura de Banco de Dados: SQLiteDbInitializer

  - Responsabilidade: Garantir a criação do banco de dados e das tabelas de forma silenciosa e automática (Auto-Migration) na inicialização do Blazor.

  - Requisitos:

    - Utilizar Microsoft.Data.Sqlite.

    - Método void InitializeDatabase(string connectionString) que execute um Dapper Execute com os scripts CREATE TABLE IF NOT EXISTS para as tabelas Projetos e ChatHistory.

    - A tabela ChatHistory deve ter uma chave estrangeira apontando para Projetos.

---

4. Repositórios de Acesso a Dados (Dapper)

  - Interfaces: IProjetoRepository e IChatHistoryRepository.

  - Responsabilidade: Isolar as consultas SQL.

  - Requisitos:

    - Injetar a Connection String ou uma Factory (ex: IDbConnectionFactory).

    - IProjetoRepository: Implementar Task<IEnumerable<Projeto>> ObterTodosAsync(), Task InserirAsync(Projeto projeto), Task AtualizarStatusAsync(string id, string status).

    - IChatHistoryRepository: Implementar Task<IEnumerable<ChatHistory>> ObterPorProjetoAsync(string projetoId) (ordenado por Timestamp crescente) e Task InserirAsync(ChatHistory chat).

---

## Entregáveis Exigidos:

Imprima o código limpo, comentado e pronto para compilar das Entidades, Interfaces, Implementações, do SQLiteDbInitializer e forneça um exemplo claro de como registrar todos esses serviços (incluindo o Dapper e a inicialização do banco de dados apontando para C:\WorkspaceIA\orquestrador.sqlite) no arquivo Program.cs de um projeto Blazor Server.

---