# Plano de Implementação: Autenticação Segura e Integração com GitHub Copilot

As recomendações que você trouxe são excelentes e se alinham perfeitamente com os padrões de segurança corporativa (*Zero Trust*). Abaixo detalho como vamos **traduzir essas recomendações de arquitetura de portal/nuvem para o cenário do nosso Orquestrador Local (BFF)**.

## Adaptação da Recomendação para Nossa Arquitetura

1. **BFF (Backend for Frontend):** 
   Como nosso projeto Web (`Tissoft.OrquestradorLocal.Web`) roda via ASP.NET Core local (Servidor Blazor), **nós já somos o BFF**. O navegador (cliente) apenas renderiza HTML. O *Handshake* OAuth, o armazenamento e as chamadas para a API do Copilot ocorrerão estritamente no código C# backend, garantindo que o Token nunca transite para o navegador do usuário.

2. **Criptografia e Armazenamento (Secrets Manager):**
   Como não temos uma AWS KMS ou Azure KeyVault local, vamos utilizar o **Data Protection API (DPAPI) nativo do Windows/.NET** ou AES-256. Isso encripta o Token usando as credenciais do próprio Sistema Operacional do desenvolvedor. Se alguém roubar o arquivo `orquestrador.sqlite`, não conseguirá descriptografar o token em outra máquina.

3. **Fluxo de Autenticação (GitHub App):**
   Em vez de pedir para o usuário colar uma chave de texto, vamos implementar o **Device Authorization Flow**. O sistema gerará um código (ex: `ABCD-1234`), o usuário entrará na página segura do GitHub, autorizará o GitHub App corporativo, e o nosso BFF receberá o token de acesso (e o Refresh Token) em background.

## Proposed Changes (Arquitetura Proposta)

### Camada de Serviços (Autenticação e Segurança)
#### [NEW] `OrquestradorIA.Data/Services/IEncryptionService.cs`
Interface para criptografar e descriptografar strings.
#### [NEW] `OrquestradorIA.Data/Services/WindowsEncryptionService.cs`
Implementação usando DPAPI (ou AES se quisermos fallback multiplataforma) para proteger o Token no banco de dados.
#### [NEW] `OrquestradorIA.Data/Services/IGitHubAuthService.cs`
Interface responsável pelo ciclo de vida OAuth (Device Flow, Refresh Token, e validação de "Seat" ativo no Enterprise).

### Camada de Serviços (Integração LLM)
#### [NEW] `OrquestradorIA.Data/Services/CopilotLlmClient.cs`
Implementará a nossa interface `ILLMApiClient`.
- Injetará internamente o `IGitHubAuthService` para resgatar o Token descriptografado *just-in-time* da memória/banco.
- Terá um mecanismo interno (Polly/Cache) para Rate Limiting e Cache Semântico, protegendo a cota de 5.000 requests/hora da organização.
- Envolverá a chamada REST usando os cabeçalhos (`Authorization: Bearer <token>`) mapeando a resposta para extrair o campo `usage` de tokens.

### Camada de UI (Configurações)
#### [MODIFY] `Tissoft.OrquestradorLocal.Web/Components/Pages/ConfiguracoesView.razor`
- Se o usuário escolher "GitHub Copilot", a tela esconderá a caixa de texto livre. Em vez disso, mostrará um botão **"Conectar ao GitHub Corporativo"**. Ao clicar, inicia-se o Device Flow, mostrando o código na tela para validação.

## User Review Required

> [!IMPORTANT]
> **Aprovação do Fluxo de Trabalho (Device Flow)**
> A abordagem de não usar um PAT (Personal Access Token) colado em tela, mas sim usar um fluxo real de autenticação (Device Flow) dá muito mais trabalho, mas é 10x mais segura e alinhada ao que você mandou. 
> 
> Você aprova essa arquitetura robusta para darmos início à codificação? Clique em **Proceed** para aprovarmos.
