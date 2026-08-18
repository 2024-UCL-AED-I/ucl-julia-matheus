# Health Atlas — Documentação

> Vertente experimental do projeto, desenvolvida na branch `feature/health-disease-catalog`.
> Documentação separada da história original do Spider-Man's Rogues Gallery (ver [docs/](../) 01–09).

## O que é

O **Health Atlas** reaproveita a ideia de catálogo de personagens do Rogues Gallery — pesquisar,
filtrar, favoritar, agrupar em coleções — e a transporta para a área da saúde: um atlas
interativo de doenças para estudantes de Biomedicina, Medicina, Enfermagem, Farmácia e áreas
relacionadas. Cada doença tem uma "ficha" com identificação, causas, sintomas, tratamento,
indicadores qualitativos e fontes — misturando a linguagem de ficha de personagem/RPG com a de
prontuário médico e enciclopédia.

**Não é uma ferramenta de diagnóstico.** Conteúdo educacional, sempre com fontes reconhecidas
(OMS, CDC, Ministério da Saúde) — ver [06-decisoes-tecnicas.md](06-decisoes-tecnicas.md).

## Índice

| Documento | Assunto |
|-----------|---------|
| [01 — Visão Geral](01-visao-geral.md) | Objetivo, público-alvo e proposta do aplicativo |
| [02 — Arquitetura](02-arquitetura.md) | Como o projeto está estruturado, pastas e por que é separado do Rogues Gallery |
| [03 — Modelo de Dados](03-modelo-de-dados.md) | Entidades, relacionamentos e o porquê dos indicadores serem qualitativos |
| [04 — Endpoints da API](04-endpoints-api.md) | Rotas REST do backend `HealthAtlas.Api` |
| [05 — Frontend](05-frontend.md) | Páginas, componentes e organização do `frontend-health` |
| [06 — Decisões Técnicas](06-decisoes-tecnicas.md) | Escolhas e trade-offs tomados durante o MVP |
| [07 — Funcionalidades](07-funcionalidades.md) | O que está implementado e o que está planejado |
| [08 — Setup e Desenvolvimento](08-setup-e-desenvolvimento.md) | Como rodar o projeto localmente |
| [09 — Histórico da Branch](09-historico-da-branch.md) | Evolução do trabalho nesta branch |

## Status

MVP experimental, na branch `feature/health-disease-catalog` — **não mesclado à `main`**. O
Spider-Man's Rogues Gallery permanece intacto e é o projeto principal do repositório; o Health
Atlas é um protótipo paralelo que, se validado, deve migrar para um repositório próprio.
