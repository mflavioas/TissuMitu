Contexto do Projeto e Restrições Arquiteturais
Você está atuando como Arquiteto Front-End e Desenvolvedor Blazor Sênior. Agora vamos conectar o pipeline de SDD (Spec-Driven Development) na interface do usuário, criando o componente visual de aprovação do plano da IA.

    Stack: C# e .NET 8 (Blazor Server).

    Estilização: Bootstrap 5 nativo.

    Dependências a Injetar: IStaticAnalyzerOrchestrator, IRoutingAgentService, IBaGetSyncService, IGatekeeperService, ISpecFactoryService, IChatInteractionService.

O Que Você Deve Construir (Componente Blazor)
Gere o código .razor para o seguinte componente e explique como integrá-lo na página ProjetoWorkspace.razor:

1. O Componente: GatekeeperPanel.razor

    Responsabilidade: Capturar a intenção inicial do projeto, rodar a varredura, exibir o status dos manifestos e disparar a fragmentação.

    UI (Bootstrap 5):

        Fase 1 (Input): Um campo de texto grande para a "Intenção Macro" (ex: "Criar rotina de integração de pagamentos"). Um botão "Analisar Ambiente e Criar Plano".

        Fase 2 (Loading): Durante o processamento, exiba um Spinner e textos dinâmicos (ex: "Lendo .csproj...", "Consultando IA Roteadora...", "Validando no Gatekeeper...").

        Fase 3 (O Plano de Voo - Semáforos): Se a validação (GatekeeperValidationResult) retornar:

            Exibir uma div com classe alert alert-success listando os ManifestosValidados (🟢).

            Exibir uma div com classe alert alert-warning listando as OportunidadesReuso (🟡).

            Exibir uma div com classe alert alert-danger listando as LacunasEncontradas (🔴).

        Fase 4 (Ação Final): Se não houver lacunas críticas, exiba o botão "Aprovar e Gerar Specs".

    Lógica de Fluxo (@code):

        Ao clicar em "Analisar":

            Executar RunEnvironmentScanAsync (varredura de arquivos).

            Buscar pacotes no BaGet (GetProprietaryPackagesAsync).

            Chamar o roteador da IA (EvaluateIntentAsync).

            Validar no Gatekeeper (ValidatePlanAsync).

        Ao clicar em "Aprovar":

            Mostrar novo spinner ("Gerando arquivos Markdown...").

            Chamar ISpecFactoryService.GenerateSpecsAsync.

            Inserir uma mensagem automática no banco (via IChatInteractionService) dizendo: "As especificações foram geradas com sucesso. Os arquivos Markdown estão salvos na pasta do projeto."

            Emitir um EventCallback para a página pai (ProjetoWorkspace.razor) informando que o painel pode ser fechado e o chat normal deve assumir a tela.

2. Integração no ProjetoWorkspace.razor

    Atualize brevemente o código do ProjetoWorkspace.razor (do Épico 7) para incluir o <GatekeeperPanel> no topo.

    Crie uma variável de controle bool isPlanningPhase. Se for true, mostra o Gatekeeper; se for false (ou seja, quando o Gatekeeper avisar que terminou via callback), mostra a interface de chat que já criamos.

Entregáveis Exigidos:
Imprima o código completo do GatekeeperPanel.razor com toda a injeção de dependência e tratamento de estados de tela (booleans de loading). Exiba também a atualização no ProjetoWorkspace.razor utilizando o <GatekeeperPanel>.