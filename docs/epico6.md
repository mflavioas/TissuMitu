Contexto do Projeto e Restrições Arquiteturais
Você está atuando como Arquiteto de Software e Desenvolvedor Sênior .NET. Todos os serviços de backend (Épicos 1 ao 5) já foram projetados conceitualmente. Agora, precisamos criar a casca física da aplicação web.

    Stack Tecnológico: C# e .NET 8 (Blazor Web App - Interatividade Server).

    Estilização: Bootstrap 5 nativo. Sem componentes de terceiros.

    Objetivo: Criar o projeto, limpar os arquivos inúteis de template da Microsoft e montar o esqueleto limpo.

O Que Você Deve Construir (Setup e CLI)
Informe ESTRITAMENTE os comandos de terminal (dotnet CLI) e os scripts C# necessários para os seguintes passos:

1. Criação e Vínculo do Projeto (CLI)

    Forneça os comandos dotnet exatos para:

        Criar um novo projeto Blazor Web App com interatividade Server (dotnet new blazor -int Server -n Tissoft.OrquestradorLocal.Web).

        Adicionar o projeto recém-criado à solução.

2. Limpeza do Boilerplate (Obrigatório)

    Liste claramente (ou forneça comandos de deleção/PowerShell) os arquivos padrão da Microsoft que devem ser DELETADOS do projeto:

        Components/Pages/Counter.razor

        Components/Pages/Weather.razor

        Qualquer arquivo WeatherForecast.cs ou serviço de clima.

    Atenção: Remova qualquer injeção desses serviços de clima ou links de navegação para essas páginas no Program.cs e no NavMenu.razor.

3. O Novo Esqueleto da UI (Bootstrap 5)

    NavMenu.razor: Reescreva o menu lateral mantendo-o minimalista e escuro (estilo sidebar clássica). Crie apenas dois links de navegação base:

        <NavLink href="/"> apontando para a "Home (Dashboard Kanban)".

        <NavLink href="/gestao-pacotes"> apontando para "Gestão de Conhecimento".

    MainLayout.razor: Mantenha a estrutura principal limpa, garantindo que a área central (onde o @Body é renderizado) ocupe a altura total da tela (min-vh-100) e tenha um fundo cinza claro (bg-light) para contrastar com os cards brancos que criaremos depois.

    Home.razor (Index): Substitua a Home original por uma página limpa contendo apenas um <PageTitle>Orquestrador SDD</PageTitle> e um container centralizado dizendo "Bem-vindo à Fábrica de Specs da Tissoft".

Entregáveis Exigidos:
Imprima os comandos CLI em blocos de código formatados, as instruções de deleção dos arquivos inúteis e o código C# / HTML (.razor) limpo para o novo NavMenu.razor, MainLayout.razor e Home.razor.