# 02 — Arquitetura

## Por que projetos separados, e não extensão do Rogues Gallery

O Health Atlas vive em `backend/HealthAtlas.Api` e `frontend-health/` — projetos **novos e
paralelos**, não uma extensão de `backend/RoguesGallery.Api` e `frontend/`. Motivos:

1. **Preservação** — o pedido explícito era manter o Rogues Gallery intacto; misturar as
   entidades de vilão e de doença no mesmo `DbContext`/app aumentaria o risco de regressão.
2. **Separação futura facilitada** — o objetivo declarado é eventualmente extrair o Health Atlas
   para um repositório próprio. Com projetos/pastas isolados, isso é copiar as pastas e ajustar
   configuração — não uma cirurgia de separação de código acoplado.
3. **Domínios diferentes** — "vilão" e "doença" não compartilham modelo de dados nem regras de
   negócio; forçar reuso de entidades geraria abstrações artificiais.

O que **é** reaproveitado do Rogues Gallery (por escolha deliberada, para não reescrever o que já
funciona): a stack (ASP.NET Core 8 + EF Core + SQLite; React + TypeScript + Tailwind + Vite), o
estilo de API (DTOs `record`, controllers finos, `EnsureCreated` em vez de migrations no MVP), a
convenção de seed a partir de código, e os padrões de frontend (mobile-first, navbar fixa,
`services/api.ts` centralizando chamadas HTTP, dark theme).

## Diagrama de camadas (backend)

```
┌────────────────────────────────────────────┐
│      Controllers (Disease, Collection)      │  ← HTTP, DTOs de entrada/saída
├────────────────────────────────────────────┤
│         Services (ImageService)             │  ← upload de imagens
├────────────────────────────────────────────┤
│   Data (AppDbContext, SeedData)             │  ← EF Core + SQLite
├────────────────────────────────────────────┤
│   Models (Disease, Symptom, Collection...)  │  ← entidades de domínio
└────────────────────────────────────────────┘
```

Sem camada de "repositório"/"serviço de negócio" separada — no volume atual (MVP, 2 controllers)
isso seria complexidade sem benefício. Ver [06 — Decisões Técnicas](06-decisoes-tecnicas.md).

## Diagrama de camadas (frontend)

```
┌────────────────────────────────────────────┐
│   Pages (Home, DiseaseDetail, Collections…) │  ← estado de tela, orquestra API
├────────────────────────────────────────────┤
│   Components (DiseaseCard, IndicatorBar…)   │  ← UI reutilizável, sem estado de rede
├────────────────────────────────────────────┤
│   services/api.ts                            │  ← único ponto de chamadas HTTP
├────────────────────────────────────────────┤
│   types/ + lib/indicators.ts                 │  ← contratos e tradução de enums
└────────────────────────────────────────────┘
```

## Estrutura de pastas

```
backend/
  HealthAtlas.Api/
    Controllers/       DiseaseController, CollectionController
    DTOs/               DiseaseDto.cs, CollectionDto.cs
    Models/             Disease, DiseaseCategory, Symptom, DiseaseSymptom,
                         DiseaseImage, DiseaseReference, Collection,
                         CollectionDisease, Enums.cs
    Data/               AppDbContext.cs, SeedData.cs
    Services/           ImageService.cs
    Properties/         launchSettings.json (porta 5199)
    wwwroot/images/diseases/   uploads de imagem (runtime)

frontend-health/
  src/
    components/         Navbar, DiseaseCard, CategoryFilter, IndicatorBar,
                         EducationalNotice
    pages/               HomePage, DiseaseDetailPage, DiseaseFormPage,
                         FavoritesPage, CollectionsPage, CollectionDetailPage
    services/api.ts      cliente HTTP
    types/               disease.ts, collection.ts
    lib/indicators.ts    tradução dos indicadores qualitativos p/ UI

docs/health/            esta documentação
```

## Portas e ambiente local

| Serviço | Porta | Observação |
|---------|-------|------------|
| `HealthAtlas.Api` | 5199 | Distinta de `RoguesGallery.Api` (5099) — permite rodar os dois ao mesmo tempo |
| `frontend-health` | 5174 | Distinta de `frontend` (5173), mesmo motivo |

Banco: `healthatlas.db` (SQLite, arquivo próprio — nunca compartilha banco com
`roguesgallery.db`).
