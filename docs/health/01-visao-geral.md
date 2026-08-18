# 01 — Visão Geral

## Origem

O Spider-Man's Rogues Gallery é um catálogo de personagens (vilões do Homem-Aranha) com busca,
filtros, favoritos e fichas visuais. A ideia central — "ficha de personagem pesquisável e
filtrável, com favoritos e imagens" — é reaproveitável para qualquer domínio que se beneficie de
um catálogo consultável. O Health Atlas aplica essa ideia à área da saúde.

## Objetivo

Ser um **atlas interativo de doenças para estudo**, não uma ferramenta de diagnóstico. O
público-alvo é estudante de:

- Biomedicina
- Medicina
- Enfermagem
- Farmácia
- áreas relacionadas à saúde

O usuário pesquisa uma doença (por nome, sintoma, agente causador, categoria, sistema do corpo ou
forma de transmissão) e vê uma "ficha" — identificação, informações clínicas resumidas,
indicadores qualitativos visuais, imagens e fontes.

## O que o app NÃO é

- Não é um sistema de diagnóstico ou triagem.
- Não gera conteúdo médico "inventado" por IA sem fonte — toda informação carrega referências
  (ver [03 — Modelo de Dados](03-modelo-de-dados.md) e [06 — Decisões Técnicas](06-decisoes-tecnicas.md)).
- Não usa métricas numéricas clínicas fabricadas (ex.: "gravidade: 7/10") — indicadores são
  classificações textuais qualitativas.
- Não tem sistema de contas/autenticação no MVP — favoritos e coleções são globais ao app local,
  no mesmo espírito de usuário único do Rogues Gallery original.

## Conceito de ficha

Cada doença é apresentada como uma combinação de:

- **Ficha de personagem/RPG** — indicadores visuais rápidos (barras/classificações).
- **Prontuário/ficha médica** — campos clínicos estruturados (sintomas, diagnóstico, tratamento).
- **Enciclopédia** — descrição, origem, contexto.
- **Dashboard moderno** — layout limpo, painéis, cards.

## Aviso educacional

O app exibe, de forma discreta (não invasiva), o aviso:

> Conteúdo com finalidade educacional. Não substitui avaliação, diagnóstico ou orientação de
> profissionais de saúde.

Ele aparece no rodapé da página inicial e da ficha de cada doença
(`src/components/EducationalNotice.tsx` no frontend).
