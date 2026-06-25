Contexto da Refatoração
Você atuará como Engenheiro de DevOps e Arquiteto .NET. A fase de geração de especificações (Specs) já está concluída. Agora precisamos construir um Pipeline de Execução Local. O sistema deve pegar os arquivos spec_*.md gerados, enfileirá-los e acionar um CLI de IA (ex: Aider) para codificar as regras uma a uma, capturando os logs do terminal para exibição em tempo real na interface do Blazor MAUI.

    Stack: C# .NET 8 (MAUI Blazor Hybrid).

    Restrição: A execução DEVE ser estritamente sequencial (um processo por vez) para proteger o consumo de memória RAM do host.

O Que Você Deve Construir:

1. Infraestrutura: O Executor de Processos (CliRunnerService)

    Crie a interface ICliRunnerService.

    Responsabilidade: Isolar a chamada nativa do Sistema Operacional (System.Diagnostics.Process).

    Requisitos do Método Task<CliExecutionResult> ExecuteAiderAsync(string workingDirectory, string specFilePath, Action<string> onLogReceived):

        Configurar o ProcessStartInfo apontando para o executável do Aider (ou CLI via cmd.exe /c).

        Definir RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false e CreateNoWindow = true.

        Assinar os eventos OutputDataReceived e ErrorDataReceived. Toda vez que o CLI cuspir uma linha no terminal, disparar o callback onLogReceived para que a UI possa reagir instantaneamente.

        Aguardar o processo terminar (WaitForExitAsync) e retornar o ExitCode.

2. Aplicação: O Gerenciador de Fila (PipelineOrchestratorService)

    Crie um serviço Scoped/Singleton IPipelineOrchestratorService.

    Responsabilidade: Ler a pasta do projeto, listar as specs, criar a fila e controlar a máquina de estados.

    Eventos de UI: Crie eventos/delegates em C# (ex: event Action OnPipelineProgressChanged) para que o componente Blazor possa se inscrever e atualizar a tela quando uma spec terminar.

    Método Task IniciarEsteiraAsync(string projetoId, string repositorioAlvoPath):

        Ler todas as specs do projeto via IFileSystemService.

        Para cada spec: Atualizar o status (UI) para "Executando...", acionar o ExecuteAiderAsync.

        Auditar o resultado final salvando o log completo daquela execução no banco SQLite (tabela ChatHistory com Role pipeline_log).

        Somente após a conclusão da spec atual, passar para a próxima.

3. UI Blazor: O Painel de Progresso (ExecutionPipelineView.razor)

    Responsabilidade: Dar total visibilidade (auditoria) do que está acontecendo por baixo dos panos.

    UI (Bootstrap 5):

        Uma Barra de Progresso (<div class="progress">) mostrando a evolução (ex: "Spec 2 de 5 concluídas - 40%").

        Uma lista com Checkboxes ou ícones indicando o status individual de cada Spec (⏳ Pendente, ⚙️ Processando, ✅ Concluído, ❌ Erro).

        O Terminal Virtual: Uma <textarea readonly> com fundo preto e texto verde/branco (estilo console), que recebe as linhas injetadas pelo delegate onLogReceived em tempo real. Deve ter autoscroll para baixo (JSInterop).

    Lógica de Integração (@code):

        Inscrever-se nos eventos do IPipelineOrchestratorService no OnInitialized.

        Chamar InvokeAsync(StateHasChanged) toda vez que receber um log ou mudança de status, pois os eventos virão de uma thread de background (o Process do C#).

Entregáveis Exigidos:
Imprima o código completo do CliRunnerService (com foco correto nos redirecionamentos de stream), a lógica de enfileiramento do PipelineOrchestratorService e o componente visual ExecutionPipelineView.razor para ser embutido na tela de Workspace.