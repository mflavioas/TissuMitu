Contexto da Refatoração
Você atuará como Arquiteto de Software e Product Owner. A nossa ferramenta baseada em Blazor MAUI Hybrid já captura os tokens e o tempo de execução (Épico 11). Agora precisamos agregar esses dados para exibir o Retorno sobre Investimento (ROI) e o esforço computacional no Dashboard principal (Home Kanban).

    Stack: C# e .NET 8 (Blazor), SQLite + Dapper.

    Padrões: Queries otimizadas no Dapper (nada de carregar tudo na memória para somar com LINQ).

O Que Você Deve Construir:

1. Modelagem de Dados (DTOs Executivos)

    Crie um novo record ProjetoTelemetriaDto:

        Projeto (Objeto Projeto original)

        TotalTokensConsumidos (int)

        TempoTotalProcessamentoIAs (long - em milissegundos)

        QuantidadeInteracoes (int)

2. Atualização do Repositório (Dapper)

    Na interface IProjetoRepository, adicione o método Task<IEnumerable<ProjetoTelemetriaDto>> ObterTodosComTelemetriaAsync().

    A Query SQL (Otimização): Escreva uma query com LEFT JOIN entre a tabela Projetos e um GROUP BY da tabela ChatHistory. A query deve somar (SUM) a coluna TotalTokens e TempoExecucaoMs, e contar (COUNT) as interações por projeto diretamente no banco SQLite, retornando os dados já mastigados para o C#.

3. Regra de Negócio (O Cálculo de ROI)

    Crie uma classe estática utilitária RoiCalculator para traduzir os números da máquina em valor humano.

    Crie o método CalcularHorasPoupadas(int totalTokens).

    A Lógica de Negócio: Assuma uma métrica teórica onde um desenvolvedor sênior digita/pensa em média 1 token a cada 2 segundos de trabalho focado. (Ex: 30.000 tokens gerados pela IA = 60.000 segundos = ~16 horas de trabalho manual poupado). Retorne uma string formatada (ex: "16h 30m").

4. Refatoração da UI (Home.razor)

    O Painel Global (Topo da Tela): Adicione uma div com a classe row mb-4 contendo 3 pequenos Cards Executivos (Bootstrap card text-white bg-dark) mostrando o total geral da fábrica:

        Card 1: 📊 Projetos Ativos.

        Card 2: 🪙 Tokens Totais Gerados.

        Card 3: ⏱️ Tempo Humano Poupado (usando o RoiCalculator com a soma de todos os tokens).

    Os Cards de Projeto (Kanban): Atualize a listagem dos projetos para iterar sobre a nova lista ProjetoTelemetriaDto.

    No rodapé de cada card de projeto, adicione um bloco discreto (ex: classe text-muted small border-top pt-2 mt-2) exibindo:

        Interações: X

        Processamento: X segundos

        Custo (Tokens): X

Entregáveis Exigidos:
Imprima o código completo da nova query SQL otimizada no IProjetoRepository, a classe utilitária de cálculo de ROI e a estrutura HTML/C# atualizada do componente Home.razor utilizando os novos DTOs.
Atualizaçao da documentação readme.md com estas novas funcionalidades.