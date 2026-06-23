Contexto do Projeto e Restrições Arquiteturais
Você está atuando como Arquiteto Front-End e Desenvolvedor Blazor Sênior. Este é o último épico da nossa UI. Precisamos de um visualizador lateral para ler os arquivos .md (Specs e Manifestos) gerados pelo nosso motor de SDD, sem sair da tela de Chat (Workspace).

    Stack: C# e .NET 8 (Blazor Server).

    Estilização: Bootstrap 5 nativo (utilizaremos o componente Offcanvas para o painel lateral).

    Dependência Externa Autorizada: Apenas para esta funcionalidade, está autorizado o uso do pacote NuGet Markdig para converter a string Markdown em HTML seguro.

    Dependências a Injetar: IFileSystemService (para ler os arquivos do disco), IOptions<WorkspaceSettings>.

O Que Você Deve Construir (Componente Blazor)
Gere o código .razor para o componente visualizador e mostre como integrá-lo no ProjetoWorkspace.razor.

1. O Componente: MarkdownViewerOffcanvas.razor

    Responsabilidade: Listar os arquivos do projeto atual e exibir o conteúdo Markdown renderizado.

    UI (Bootstrap 5 Offcanvas):

        Crie uma estrutura base de <div class="offcanvas offcanvas-end"...> do Bootstrap 5.

        Cabeçalho (offcanvas-header): Título "Arquivos do Projeto" e o botão nativo de fechar (btn-close).

        Corpo (offcanvas-body): >     * Navegação: Um <select> ou grupo de botões listando todos os arquivos .md disponíveis na pasta do projeto (ex: project.md, spec_ui.md, spec_database.md).

            Área de Leitura: Uma div onde o conteúdo do arquivo selecionado será exibido.

    Lógica de Fluxo (@code):

        Um método public async Task OpenAsync(string projetoId) que pode ser chamado pelo componente pai para abrir o painel. Este método deve usar o IFileSystemService para listar os arquivos dentro do diretório do projeto.

        Um método CarregarArquivoAsync(string fileName) atrelado à mudança de seleção do <select>. Ele lê o texto bruto do .md.

        Utilize Markdown.ToHtml(textoBruto, pipeline) da biblioteca Markdig e exiba na tela convertendo para (MarkupString).

2. Integração no ProjetoWorkspace.razor

    Atualize o ProjetoWorkspace.razor (dos Épicos 7 e 8).

    Adicione um botão no cabeçalho do Workspace (ao lado do nome do projeto) escrito: "📄 Ver Documentação".

    Instancie o <MarkdownViewerOffcanvas @ref="viewerOffcanvas" /> no final do arquivo.

    Ao clicar no botão "Ver Documentação", chame viewerOffcanvas.OpenAsync(ProjetoId).

Entregáveis Exigidos:
Imprima o código completo do MarkdownViewerOffcanvas.razor e mostre as linhas exatas que devem ser inseridas no ProjetoWorkspace.razor para invocar o painel lateral. Lembre-se de adicionar a instrução CLI para instalar o pacote Markdig.