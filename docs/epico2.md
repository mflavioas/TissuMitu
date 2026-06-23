# Contexto do Projeto e Restrições Arquiteturais

Você está atuando como Arquiteto de Software e Desenvolvedor Sênior .NET. Estamos construindo o "Motor de Varredura Estática" para o nosso Orquestrador de IA Local SDD.

- Stack Tecnológico: C# e .NET 8.

- Restrição Crítica (Memória): O sistema roda em uma máquina i5 com 16GB de RAM. É ESTRITAMENTE PROIBIDO importar bibliotecas pesadas de análise de código da Microsoft (como Microsoft.CodeAnalysis ou Roslyn completo). Toda a leitura de arquivos .csproj e .xml deve ser feita de forma ultra-leve utilizando o System.Xml.Linq (XDocument) nativo.

- Dependências Prontas: Assuma que a interface IFileSystemService (do Épico 1) já existe e está registrada, possuindo o método Task WriteTextAsync(string path, string content).
    
- Nunca deixe connectionString, URLs, Chaves, Senhas em Codigo HardCoded, use sempre configurações appSettings e Injeção de Dependência

---

## O Que Você Deve Construir (Fase 2: Motor de Varredura Estática)

Gere o código C# para os seguintes serviços:

---

1. Infraestrutura/Domínio: ProjectScannerService

  - Interface: IProjectScannerService

  - Responsabilidade: Ler um arquivo .csproj e extrair metadados arquiteturais e o Tipo do Projeto.

  - Requisitos:

    - Método Task<string> ScanCsprojAsync(string csprojFilePath).

      - Ler o arquivo XML do .csproj.

      - Classificação do Tipo de Projeto: Ler o atributo Sdk da tag raiz <Project> e a tag <OutputType> (se existir). Aplicar a seguinte regra de negócio:

        - Se Sdk contiver "Web", classificar como "Web / API".

        - Se <OutputType> for "Exe", classificar como "Worker / Console".

        - Caso contrário, classificar como "Class Library".

      - Extrair a tag <TargetFramework>.

      - Iterar sobre todos os <PackageReference> e extrair o atributo Include (o nome do pacote NuGet).

      - Retorno: Retornar uma string formatada em Markdown. Exemplo:
        **Projeto:** NomeDoArquivo
        **Tipo:** Web / API
        **Framework:** net8.0
        **Pacotes Encontrados:** Dapper, MediatR...

---

2. Infraestrutura/Domínio: XmlDocumentationScannerService

  - Interface: IXmlDocumentationScannerService

  - Responsabilidade: Ler o arquivo .xml gerado pelo compilador do .NET (ativado via GenerateDocumentationFile) e extrair as oportunidades de reuso.

  - Requisitos:

    - Método Task<string> ScanXmlDocsAsync(string xmlFilePath).

    - Ler o documento XML. O padrão do .NET gera uma tag raiz <doc>, dentro dela <members>, e dentro <member name="T:Namespace.Classe"> ou name="M:...".

    - Extrair o atributo name do <member> e o texto da tag interna <summary>.

    - Retorno: Retornar uma string formatada em Markdown como um catálogo. Exemplo:
      * **[Classe/Método]:** Namespace.Classe - Texto do summary limpo.

---

3. Orquestração: StaticAnalyzerOrchestrator

  - Interface: IStaticAnalyzerOrchestrator

  - Responsabilidade: Unir os dois scanners e gravar a saída no disco, preparando o terreno para a IA.

  - Requisitos:

    - Injetar no construtor: IProjectScannerService, IXmlDocumentationScannerService e o IFileSystemService (do Épico 1).

    - Método Task RunEnvironmentScanAsync(string projectDirectoryPath, string outputWorkspacePath).

    - Fluxo Obrigatório:

      - Buscar todos os arquivos .csproj no projectDirectoryPath.

      - Para cada um, rodar o ScanCsprojAsync e concatenar os resultados.

      - Gravar o resultado concatenado usando IFileSystemService no arquivo project.md dentro do outputWorkspacePath.

      - Buscar todos os arquivos .xml de documentação gerados no diretório (ex: na pasta bin/Debug/... ou na raiz do projeto, assuma que a extensão é .xml e corresponde aos projetos).

      - Rodar o ScanXmlDocsAsync e concatenar os resultados.

      - Gravar o resultado concatenado no arquivo catalogo_reuso.md dentro do outputWorkspacePath.

--- 

## Entregáveis Exigidos:

Imprima o código C# limpo e comentado das Interfaces, Implementações e o registro no IServiceCollection. Implemente um bom tratamento de exceções (blocos try/catch).

---