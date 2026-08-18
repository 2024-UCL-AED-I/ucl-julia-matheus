# 05 — Frontend

App em `frontend-health/`, React + TypeScript + Tailwind + Vite, mobile-first (mesma abordagem do
`frontend/` do Rogues Gallery), tema escuro com paleta própria `atlas` (ciano/`teal` para saúde,
âmbar para indicadores, definida em `tailwind.config.js`).

## Rotas

| Rota | Página | Descrição |
|------|--------|-----------|
| `/` | `HomePage` | Busca + filtro por categoria + grade de doenças |
| `/favoritos` | `FavoritesPage` | Doenças favoritadas |
| `/colecoes` | `CollectionsPage` | Lista de coleções + criação rápida |
| `/colecoes/:id` | `CollectionDetailPage` | Doenças da coleção, editar/excluir coleção, remover doença |
| `/doenca/novo` | `DiseaseFormPage` | Criar doença |
| `/doenca/:id` | `DiseaseDetailPage` | Ficha completa (estilo ficha de personagem) |
| `/doenca/:id/editar` | `DiseaseFormPage` | Editar doença |

## Componentes principais

- **`Navbar`** — navegação inferior fixa (Atlas / Favoritos / Coleções / Nova), mesmo padrão do
  Rogues Gallery.
- **`DiseaseCard`** — card da grade: imagem, selo de gravidade, botão de favorito, nome, nome
  científico, categorias.
- **`CategoryFilter`** — chips horizontais de categoria (scroll horizontal, mobile-first).
- **`IndicatorBar`** — barra de indicador qualitativo: rótulo + valor textual + barra de 4
  segmentos coloridos (nunca um número isolado). Ver `src/lib/indicators.ts`.
- **`EducationalNotice`** — aviso educacional discreto, usado no rodapé de `HomePage` e
  `DiseaseDetailPage`.

## Ficha da doença (`DiseaseDetailPage`)

Estrutura, de cima para baixo:

1. Hero — imagem principal (ou placeholder 🧬), nome, nome científico, categorias, botão voltar,
   botão de favoritar.
2. Identificação — outros nomes, especialidade, descrição.
3. Painel de **Indicadores** — grade 2 colunas com as 7 `IndicatorBar`, mais a nota de contexto.
4. Sintomas — chips com frequência.
5. Painéis de informação clínica (causa, agente, origem, transmissão, fatores de risco, órgãos
   afetados, diagnóstico, tratamento, prevenção, complicações, prognóstico) — cada painel só
   aparece se o campo tiver conteúdo.
6. Adicionar a coleção — lista de coleções existentes com toggle de pertencimento, mais criação
   rápida de coleção nova já adicionando a doença atual.
7. Fontes e referências.
8. Ações — Editar / Excluir.
9. Aviso educacional.

## `services/api.ts`

Único ponto de chamadas HTTP do frontend (mesmo padrão do Rogues Gallery): `api.diseases.*` e
`api.collections.*`. Resolve URL base via `VITE_API_URL` (produção) ou proxy do Vite (dev). Trata
respostas `204` como `void` e lança `ApiError` em respostas não-OK.

## `lib/indicators.ts`

Mapeia cada valor de enum vindo do backend (`Severity`, `Transmissibility`, ...) para
`{ label, level, tone }`: rótulo em português, nível 1–4 (comprimento de barra) e tom de cor
(`good`/`warn`/`bad`/`neutral`). É a única camada que "traduz" os indicadores qualitativos para
algo visual — o dado bruto do backend continua sendo texto, nunca número.
