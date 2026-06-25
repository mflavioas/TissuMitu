Olhando o projeto vi que existem varios pontos onde possues systemPrompts injetados. Como seria a melhor forma de armazenar esses prompts internos para que não fiquem em hardcoded e eu possa sem ter que alterar o projeto personalizar esses prompts refinando meu pipeline sem ter que gerar versoes novas ? 

Cenário de Uso

Cenário 1: Atualização de Pipeline de Classificação

O usuário deseja alterar o pipeline de classificação, adicionando mais critérios ou refinando as instruções. Atualmente, o prompt do classificador está embutido no código.

Problema Atual

O usuário precisa editar o código-fonte para alterar o prompt.

Melhoria Proposta

O sistema deve permitir que o usuário armazene e gerencie os prompts em um arquivo externo (ex: YAML, JSON) ou em um banco de dados.

Benefício

O usuário pode ajustar o pipeline e gerar novas versões sem modificar o código-fonte do projeto.

Cenário 2: Ajuste de Estratégias de Resposta

O usuário quer modificar as estratégias de resposta do sistema para lidar com cenários específicos de ambiguidade ou falta de informação.

Problema Atual

As estratégias estão hardcoded no código, exigindo edição manual e risco de introduzir bugs.

Melhoria Proposta

Os prompts das estratégias devem ser facilmente configuráveis pelo usuário.

Benefício

O usuário pode testar diferentes abordagens sem impactar a estabilidade do projeto.

Cenário 3: Personalização de Comportamento

O usuário deseja personalizar o comportamento do assistente para diferentes contextos (ex: comercial vs. suporte técnico).

Problema Atual

Não há diferenciação clara de prompts por contexto, dificultando a personalização.

Melhoria Proposta

Implementar um sistema de perfis ou arquivos de configuração para cada contexto.

Benefício

O usuário pode ter múltiplos perfis de prompt e alternar entre eles conforme necessário.

Impacto da Melhoria

Flexibilidade: O usuário ganha autonomia para ajustar o sistema sem depender de desenvolvedores.

Manutenibilidade: O código fica mais limpo e fácil de manter, separando lógica de configuração.

Escalabilidade: O sistema pode suportar múltiplos pipelines e estratégias sem complexidade crescente.

Agilidade: Novas versões do pipeline podem ser geradas rapidamente apenas alterando arquivos de configuração.

Solução

Armazenar Prompts em Arquivos de Configuração

Implementar um sistema de arquivos (ex: YAML, JSON) para armazenar os prompts.

Exemplo de estrutura:

# prompts/classification.yaml


classificar_consulta:

  system_prompt: |

    Você é um classificador de consultas de clientes...

  messages:

    - role: "system"

      content: "{system_prompt}"

    - role: "user"

      content: "{user_query}"


Armazenar Estratégias em Arquivos

# prompts/strategies.yaml


strategies:

  - name: "clarification_request"

    type: "prompt"

    prompt: "Você é um assistente que precisa de mais informações..."

  - name: "information_providing"

    type: "prompt"

    prompt: "Você é um assistente que fornece informações..."


Interface de Gerenciamento

Criar uma interface simples para gerenciar os prompts:

Listar prompts existentes

Visualizar prompt atual

Editar prompt

Salvar alterações

Gerar nova versão

Versões e Histórico

Manter histórico de versões dos prompts:

Cada alteração gera uma nova versão

Permitir rollback para versões anteriores

Exemplo: /artifacts/prompts/v1.0/classification.yaml, v1.1, etc.

Integração com Pipeline

O pipeline deve carregar os prompts dinamicamente:

# Exemplo de código (conceitual)


from langchain_community.document_loaders import YAMLoader


class Pipeline:

  def __init__(self, config_path: str = "prompts/config.yaml"):

    self.prompts_config = YAMLoader.load(config_path)

  

  def run(self, user_query: str) -> str:

    classification_prompt = self.prompts_config["classification"]["messages"]

    # ... processar consulta

    strategy_prompt = self.prompts_config["strategies"]["clarification_request"]

    # ... processar estratégia


Considerações Técnicas

Formato de Arquivo

YAML - Legível por humanos, bom para estruturas hierárquicas

JSON - Padrão para APIs, bom para integração programática

Formato Misto - YAML com JSON embedido para prompts longos

Armazenamento

Local: Arquivos no sistema de arquivos

Remoto: S3, Google Cloud Storage

Banco de Dados: PostgreSQL, MongoDB

Versionamento

Git - Se usar arquivos de configuração

Ferramentas de versionamento de LLM - Weights & Biases, MLflow

Validação

Testes unitários para cada prompt

Ambiente de staging para validação

Benchmarking antes de promover para produção

Segurança

Controle de acesso aos arquivos de prompt

Sanitização de prompts contra injeção

Logs de alterações

Estratégias Alternativas

Sistema de Templates

Usar um sistema de templates com placeholders:

# prompt_template.txt



Você é:

{role}

{domain}


Sua tarefa:

{task}


Instruções:

{instructions}


Contexto:

{context}


Você pode gerar:

{output_format}


Exemplo:

{example}


# app.py



class Pipeline:

  def __init__(self):

    template = Template.load("prompt_template.txt")

    self.classification_prompt = template.render(

      role="classificador",

      domain="vendas",

      task="classificar consultas de clientes",

      instructions="Classifique em: alta prioridade, média, baixa",

      context=None,

      output_format="JSON",

      example="Consulta: 'Preciso de um orçamento' -> Prioridade: alta"

    )


Benefícios do Template: Reutilização, consistência, fácil alteração de parâmetros

Banco de Dados com RLS (Row Level Security)

Cada prompt armazenado em uma tabela:

# table prompts



id: 1

name: "classification"

version: 1

prompt: |

  Você é um classificador...

context: "classification_v1"

created_at: "2023-01-01"

created_by: "user_123"

tags: ["prod", "classificacao"]


RLS permite isolamento de prompts por usuário ou contexto.



Sistema de Versionamento de Prompts (PFAS)

Documento: /artifacts/Prompts-Flexible-Artifact-Specification-PFAS-Draft-01.md

Estado: Pendente

Última modificação: 2026-06-25

Status: Rascunho

Status: Rascunho

Introdução

Este documento propõe o desenvolvimento de um Sistema de Versionamento de Prompts (PFAS - Prompt Files Versioning System) para o projeto TissuMitu.

Atualmente, os prompts estão embutidos diretamente no código-fonte, dificultando a personalização, manutenção e evolução do sistema.

O PFAS visa resolver esse problema implementando uma arquitetura que separe os prompts da lógica do código