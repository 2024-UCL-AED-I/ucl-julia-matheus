# 09 — Histórico da Branch `feature/health-disease-catalog`

Registro da evolução do trabalho nesta branch, em ordem cronológica. Complementa (não substitui)
o histórico de commits do Git.

## 2026-08-18 — Criação do MVP

1. Análise do repositório existente (README, `docs/`, backend `RoguesGallery.Api`, frontend
   `frontend/`) para entender estrutura, padrões e histórico antes de alterar qualquer coisa.
2. Criação da branch `feature/health-disease-catalog` a partir de `main`.
3. Backend `HealthAtlas.Api`: modelos de domínio (`Disease`, `DiseaseCategory`, `Symptom`,
   `DiseaseSymptom`, `DiseaseImage`, `DiseaseReference`, `Collection`, `CollectionDisease`,
   indicadores qualitativos em `Enums.cs`), `AppDbContext`, endpoints REST
   (`DiseaseController`, `CollectionController`), serviço de upload de imagem.
4. Seed inicial com 8 doenças reais (Dengue, Tuberculose, Candidíase, Malária, Diabetes tipo 1,
   Hipertensão arterial, Asma, Anemia falciforme), cada uma com referências de fontes reconhecidas
   (OMS, CDC, Ministério da Saúde).
5. Durante testes manuais dos endpoints: corrigido bug de sintomas duplicados no seed (violação de
   constraint de unicidade) e trocada a busca de `string.Contains` (case-sensitive no provider
   SQLite) para `EF.Functions.Like` (case-insensitive) — ver
   [06 — Decisões Técnicas](06-decisoes-tecnicas.md).
6. Frontend `frontend-health`: scaffold Vite + React + TypeScript + Tailwind, tipos e cliente de
   API, componentes compartilhados, e as seis páginas (Atlas/Home, Detalhe da doença, Formulário,
   Favoritos, Coleções, Detalhe da coleção).
7. Validação end-to-end via navegador (Claude in Chrome): fluxo completo de busca, abertura de
   ficha, criação de coleção, adição de doença à coleção, criação de doença via formulário —
   todos funcionando contra a API real.
8. Documentação em `docs/health/` (este diretório) e atualização do `README.md` raiz.

## Estado ao final desta sessão

Ver resumo entregue ao usuário na conclusão da tarefa (build, testes e checklist de validação).
