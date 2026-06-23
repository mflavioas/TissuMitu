Contexto da Refatoração
Você atuará como Arquiteto de Software. O nosso motor de leitura do legado (Épico 2) concatenava todos os <summary> em um grande catalogo_reuso.md. Isso vai estourar o limite de tokens da IA local. Vamos substituir essa abordagem por um sistema RAG (Retrieval-Augmented Generation) leve, armazenando vetores no SQLite e calculando a similaridade por cosseno no próprio C#.

    Stack: C# e .NET 8.

    Restrição: Sem bibliotecas vetoriais externas. Usaremos System.Text.Json, Dapper e matemática (Cosine Similarity) nativa.

O Que Você Deve Construir:

1. Configuração e Cliente de Embeddings

    Atualize a LlmSettings para incluir EmbeddingModelName (ex: nomic-embed-text ou all-minilm).

    Crie a interface IEmbeddingClient com o método Task<float[]> GenerateEmbeddingAsync(string text).

    Implemente no LocalLlmClient (que já existe). Ele deve fazer uma chamada HTTP POST para o endpoint do provider (ex: /api/embeddings no Ollama ou /v1/embeddings no LM Studio) passando o texto e o modelo configurado, retornando o array de floats (vetor).

2. Banco de Dados e Entidade Vetorial (SQLite + Dapper)

    Crie o record ReusoItem: Id (string), NomeClasse (string), Descricao (string), VetorJson (string - o array de float serializado).

    Atualize o SQLiteDbInitializer para criar a tabela CatalogoReusoVetorial (Id, NomeClasse, Descricao, VetorJson).

    Crie o IReusoVectorRepository com os métodos:

        Task InserirOuAtualizarAsync(ReusoItem item)

        Task<List<ReusoItem>> ObterTodosAsync()

3. Refatoração do XmlDocumentationScannerService

    Nova Lógica: Ao ler o arquivo .xml, para cada <member> extraído (nome da classe e summary):

        Concatene o nome + summary.

        Chame IEmbeddingClient.GenerateEmbeddingAsync para obter o vetor daquela classe.

        Serialize o vetor para JSON (JsonSerializer.Serialize).

        Salve no banco via IReusoVectorRepository.

    Nota: O arquivo catalogo_reuso.md gigante deixa de existir no disco.

4. O Motor de Busca Semântica (C# Cosine Similarity)

    Crie o SemanticSearchService (Interface ISemanticSearchService).

    Método: Task<string> BuscarContextoRelevanteAsync(string userIntent, int maxItems = 5)

    Lógica Matemática Ultrarrápida:

        Gere o embedding da intenção do usuário (userIntent) chamando IEmbeddingClient.

        Busque todos os itens no IReusoVectorRepository.

        Em memória (LINQ), deserialize o VetorJson de cada item de volta para float[].

        Calcule a Similaridade de Cosseno (Cosine Similarity) entre o vetor da intenção e o vetor de cada item da base. (Forneça o método privado CalculateCosineSimilarity(float[] v1, float[] v2) otimizado usando System.Numerics se possível).

        Ordene decrescente pela similaridade e pegue os Top N (maxItems).

        Formate os itens retornados em uma string Markdown e a devolva. Essa string enxuta será a nova entrada para o Prompt da IA na Fase 1 e Fase 3.

Entregáveis Exigidos:
Imprima o código completo do IEmbeddingClient, a lógica de Cosine Similarity otimizada no SemanticSearchService e as atualizações do Repositório SQLite para armazenar os vetores.