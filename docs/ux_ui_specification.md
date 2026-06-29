# Especificação de UX/UI - Orquestrador IA

Este documento consolida todas as diretrizes, fluxos e componentes da camada de apresentação (UX/UI) extraídos da documentação técnica (`/docs`). O objetivo principal é servir como **baseline (linha de base)** para validar as implementações atuais (projetos Web/Desktop) e orientar futuras migrações para novas tecnologias de front-end.

---

## 1. Diretrizes Gerais de Design e Estilo

- **Linguagem Visual:** Minimalista e focada em produtividade.
- **Framework Base:** O design foi projetado em torno do **Bootstrap 5** nativo, sem a necessidade de bibliotecas de componentes externas pesadas.
- **Estilização Adicional:** CSS inline simples ou classes utilitárias para lidar com rolagem (`overflow-auto`) e dimensionamento (`flexbox`, `h-100`).
- **Padrão de Ícones:** Recomenda-se o uso de Bootstrap Icons (ou similar, ex: FontAwesome/OpenIconic).
- **Responsividade:** Embora o foco atual seja Desktop/MAUI, o grid system do Bootstrap (`row`, `col`) deve ser usado para garantir adaptabilidade da janela.

---

## 2. Componentes e Telas Principais

### 2.1. Dashboard Principal (Home Kanban)
A porta de entrada do usuário. Serve como visão gerencial e atalho para a fábrica de software.

**Referência Documental:** Épico 7, Refatoração 04

- **Painel Executivo Global (Topo):**
  - **Cards de Métricas:** 3 painéis escuros (ex: `bg-dark text-white`) exibindo telemetria consolidada:
    1. Projetos Ativos.
    2. Tokens Totais Gerados.
    3. ROI (Tempo Humano Poupado).
- **Ações Principais:**
  - Botão de destaque "Novo Projeto (Nova Task)".
- **Grid de Projetos (Kanban):**
  - Renderizado através de um grid (`col-md-4`).
  - **Cards de Projeto:** Cada projeto é um `div class="card"` interativo.
  - **Conteúdo do Card:** Nome do Projeto, Data de Criação e Status (representado por Badges coloridos, ex: Azul para "Ideação", Verde para "Concluído").
  - **Rodapé do Card (Telemetria):** Um bloco discreto (`text-muted small`) contendo o número de Interações, Tempo de Processamento e Custo Total (Tokens) daquele projeto específico.
  - **Interação:** O clique no Card redireciona para a Sala de Guerra (`/workspace/{Id}`).

### 2.2. Sala de Guerra (Projeto Workspace)
A tela central de trabalho onde ocorre o "Pair Programming" com o Arquiteto Virtual e a execução das tarefas.

**Referência Documental:** Épico 7, Refatoração 03

- **Layout Geral:**
  - Dividido via Flexbox (`d-flex flex-column h-100`).
- **Cabeçalho (Header):**
  - Título com o Nome do Projeto.
  - Botões de Ação: "Auditar Arquivo Fonte", "Iniciar Esteira", "Ver Documentação", "Voltar ao Dashboard".
- **Área de Chat (Histórico):**
  - Ocupa a maior parte da tela, com `overflow-auto`.
  - **Balões de Mensagem:** Alinhados à direita para o Usuário (fundo primário) e à esquerda para a IA/Auditor (fundo branco/claro ou amarelo para QA).
  - **Assinatura:** Indicativo visual de quem enviou ("Você", "Arquiteto IA", "Auditor QA").
  - **Telemetria Inline:** Abaixo das mensagens da IA, exibir discretamente o tempo gasto e o consumo de tokens (Prompt / Completion / Total).
  - **Spinner de Carregamento:** Indicador visual (ex: 3 pontinhos ou spinner) exibido enquanto a IA processa a resposta.
- **Área de Input (Rodapé):**
  - Caixa de texto (`textarea`) simples.
  - Suporte a envio via botão "Enviar" ou tecla de atalho (`Ctrl+Enter` / `Enter`).

### 2.3. Painel de Gatekeeper (Planejamento)
Um componente que se sobrepõe ou substitui a área de input quando o projeto está na "Fase de Planejamento".

**Referência Documental:** Épico 8

- **Objetivo:** Travar a execução prematura do código.
- **Interação:** Solicita aprovação humana sobre o escopo, arquitetura ou testes gerados antes de liberar a conversa livre ou a esteira de execução.

### 2.4. Painel de Progresso da Esteira (Execution Pipeline)
Componente ativado ao clicar em "Iniciar Esteira".

**Referência Documental:** Épico 13

- **Layout:** Acoplado dentro da tela de Workspace.
- **Terminal Virtual:** Uma área de texto preta que recebe os logs do motor em tempo real (stdout/stderr).
- **Indicadores:** Mostra visualmente qual manifesto (`.md`) está sendo executado no momento e o status geral (Running/Success/Failed).

### 2.5. Visualizador Markdown (Offcanvas)
Visualizador lateral integrado para ler documentos técnicos gerados pela IA sem sair da tela de chat.

**Referência Documental:** Épico 9

- **Implementação:** Componente do tipo "gaveta lateral" (Offcanvas do Bootstrap).
- **Funcionalidade:** Lê o texto do arquivo `.md` e renderiza em HTML estruturado. Deve permitir rolagem independente e fechamento fácil para não interromper o contexto da conversa principal.

### 2.6. Modal de Auditoria de Código (QA Loop Reverso)
Um pop-up focado na qualidade de código.

**Referência Documental:** Refatoração 03

- **Implementação:** Modal do Bootstrap 5.
- **Formulário:** Solicita ao usuário o caminho físico do arquivo Fonte (.cs/.ts) e o caminho da Especificação correspondente (.md).
- **Ação:** Dispara a IA Auditora para gerar o veredito, que é então injetado e exibido no fluxo da Sala de Guerra.

### 2.7. Tela de Configurações Dinâmicas
Área de gerenciamento global das variáveis do sistema.

**Referência Documental:** Épico 14

- **Navegação Interna:** Utilização de Tabs (Abas) do Bootstrap para categorizar: "Workspace", "Integração LLM", "Banco de Dados", etc.
- **Formulários:** Campos de texto (com suporte a password para chaves de API), selects e toggles que atualizam em tempo real a tabela de configurações no SQLite.

### 2.8. Tela de Gestão de Pacotes (BaGet / NuGet)
Interface para criar catálogos de componentes técnicos que o LLM poderá consumir.

**Referência Documental:** Épico 10

- **Lista de Pacotes:** Grid ou Tabela contendo pacotes extraídos da fonte local.
- **Área de Snippet:** Campo para o arquiteto/desenvolvedor colar código de exemplo de uso daquele pacote.
- **Ação:** Botão "Criar Manifesto" para gerar as instruções semânticas que o LLM lerá no futuro.

---

## 3. Critérios de Validação Futura

Para validar se uma camada de apresentação está completa (seja ela Blazor, React, Vue, ou nativa), verifique:
- [ ] O Dashboard reflete fielmente os dados do Banco, com cálculo de ROI em tempo real?
- [ ] A Sala de Guerra suporta rolagem contínua e divide as mensagens de forma semântica (Usuário vs IA vs Auditor)?
- [ ] O feedback visual (spinners/loaders) é imediato assim que a IA é acionada?
- [ ] As métricas de observabilidade (Tokens/Tempo) estão visíveis no nível das interações individuais e no dashboard gerencial?
- [ ] A navegação entre Telas Base (Home, Workspace, Configurações, Pacotes) ocorre de forma fluída sem perda de estado crítico?
