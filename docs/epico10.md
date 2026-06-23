Contexto do Projeto
Você está atuando como Arquiteto Sênior .NET. Este é o épico de encerramento. Precisamos criar a tela de gerenciamento de conhecimento (onde o usuário ensina a IA sobre pacotes proprietários) e consolidar as configurações do sistema.

O Que Você Deve Construir:

1. A Tela de Gestão de Pacotes (GestaoPacotes.razor)

    Rota: /gestao-pacotes

    Dependências: IBaGetSyncService, IFileSystemService, ILLMApiClient, IOptions<WorkspaceSettings>.

    UI (Bootstrap 5):

        Um botão no topo: "Sincronizar com BaGet".

        Uma lista (tabela ou cards) exibindo os pacotes retornados pelo serviço.

        Ao lado de cada pacote, um botão "Criar Manifesto".

        Ao clicar em "Criar Manifesto", exiba uma área de texto (textarea) pedindo: "Cole aqui um exemplo de uso (snippet) da classe/pacote {NomeDoPacote}".

        Um botão "Gerar Manifesto com IA".

    Lógica (@code):

        Ao clicar em gerar, monte um prompt instruindo a IA: "Crie um documento Markdown técnico explicando como usar este pacote com base neste snippet...".

        Envie para ILLMApiClient.GenerateTextAsync.

        Salve o resultado usando IFileSystemService na pasta Manifestos com o nome Manifesto_{NomeDoPacote}.md.

2. O Template do appsettings.json

    Forneça o arquivo appsettings.Development.json completo, preenchido com valores de exemplo focados no nosso ambiente local, mapeando perfeitamente as classes:

        LlmSettings (Ex: Provider LMStudio, URL localhost:1234, ModelName, etc).

        WorkspaceSettings (Ex: BasePath C:\WorkspaceIA).

        BaGetSettings (Ex: ServerUrl e PackagePrefix).

        ChatModeSettings (Ex: MaxHistoryMessagesToKeep = 5).

Entregáveis Exigidos:
O código completo de GestaoPacotes.razor e o JSON estruturado do appsettings.json.