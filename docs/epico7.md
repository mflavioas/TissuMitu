Contexto do Projeto e Restrições Arquiteturais
Você está atuando como Arquiteto Front-End e Desenvolvedor Blazor Sênior. Os serviços de backend, repositórios (Dapper + SQLite) e integrações de IA já estão definidos. Agora você construirá as telas principais.

    Stack: C# e .NET 8 (Blazor Server).

    Estilização: EXCLUSIVAMENTE Bootstrap 5 nativo e CSS inline simples para rolagem. Sem bibliotecas de componentes externas.

    Dependências a Injetar: IProjetoRepository, IChatHistoryRepository, IChatInteractionService, NavigationManager.

O Que Você Deve Construir (Telas Blazor)
Gere o código .razor (incluindo o bloco @code e injeções) para as seguintes páginas:

1. A Tela Inicial (Home.razor / Dashboard Kanban)

    Rota: / (Substitua a Home atual).

    Responsabilidade: Listar todos os projetos existentes e permitir a criação de um novo.

    UI (Bootstrap 5):

        Um botão principal no topo: "Novo Projeto (Nova Task)".

        Um Grid (row, col-md-4) exibindo os projetos retornados pelo IProjetoRepository.ObterTodosAsync().

        Cada projeto deve ser renderizado como um Card (div class="card"), exibindo o Nome, o Status (com um badge colorido: ex. Azul para "Ideação", Verde para "Concluído") e a Data.

        Ao clicar em um card, o usuário é redirecionado via NavigationManager para a rota /workspace/{IdDoProjeto}.

    Lógica: Implemente um método simples atrelado ao botão "Novo Projeto" que insere um registro em branco/iniciado no SQLite via repositório e redireciona para o Workspace recém-criado.

2. A Tela de Workspace (ProjetoWorkspace.razor)

    Rota: /workspace/{ProjetoId}

    Responsabilidade: Ser a sala de guerra do projeto. Onde ocorre a interação com o LLM (O Chat Mode) e a visualização do histórico.

    UI (Bootstrap 5):

        Layout Dividido: Use uma estrutura de flexbox (d-flex flex-column h-100).

        Cabeçalho: Exibe o nome do projeto atual e um botão para "Voltar ao Dashboard".

        Área de Mensagens (O Histórico): Uma div com overflow-auto que ocupa a maior parte da tela.

            Faça um foreach na lista de mensagens retornada por IChatHistoryRepository.ObterPorProjetoAsync(ProjetoId).

            Diferencie visualmente o balão do usuário (bg-primary text-white, alinhado à direita) do balão da IA (bg-light border, alinhado à esquerda).

            Exiba um "Loading Spinner" do Bootstrap quando a IA estiver processando a resposta.

        Área de Input (O Rodapé): Um input group no rodapé grudado embaixo.

            Uma <textarea> ou <input> para digitar a intenção/mensagem.

            Um botão "Enviar". Ao clicar ou apertar Enter, trava o input (desabilita), adiciona a mensagem do usuário na tela instantaneamente, ativa o Spinner, e chama o IChatInteractionService.SendProjectMessageAsync.

    Lógica de Estado (@code):

        No OnInitializedAsync, carregue o histórico inicial do projeto.

        Após o envio da mensagem e o retorno da IA, atualize a lista de mensagens localmente e chame StateHasChanged() para re-renderizar.

Entregáveis Exigidos:
Imprima APENAS o código completo dos arquivos Home.razor e ProjetoWorkspace.razor. Garanta que a rolagem da área de chat funcione corretamente e que a experiência seja responsiva e assíncrona.