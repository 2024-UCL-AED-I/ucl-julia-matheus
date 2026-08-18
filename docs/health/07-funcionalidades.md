# 07 — Funcionalidades

## Implementadas

- Catálogo de doenças com busca (nome, nome científico, outros nomes, agente causador, forma de
  transmissão, órgãos afetados, sintomas) e filtro por categoria.
- Ficha completa da doença: identificação, informações clínicas, indicadores qualitativos
  visuais, sintomas com frequência, fontes e referências.
- Indicadores qualitativos (gravidade, transmissibilidade, risco de complicações, mortalidade,
  curabilidade, prevenibilidade, disponibilidade de tratamento) com nota de contexto por doença.
- Criar, editar e excluir doença (formulário completo, incluindo categorias e sintomas).
- Favoritar/desfavoritar doença.
- Página de favoritos.
- Coleções: criar, editar (nome/descrição), excluir, favoritar; adicionar e remover doenças.
- Upload de imagem para doença (endpoint pronto; UI de upload ainda não exposta na ficha — ver
  planejadas).
- Fontes e referências por doença (título, instituição, URL, data de consulta, data de revisão).
- Aviso educacional discreto.
- Base de dados inicial: 8 doenças reais (Dengue, Tuberculose, Candidíase, Malária, Diabetes tipo
  1, Hipertensão arterial, Asma, Anemia falciforme) cobrindo 8 categorias diferentes, todas com
  referências de fontes reconhecidas (OMS, CDC, Ministério da Saúde).

## Planejadas (não implementadas neste MVP)

- **UI de upload de imagem na ficha** — o endpoint `POST /api/disease/{id}/images` existe e
  funciona; falta o formulário no frontend para chamá-lo (análogo ao que o Rogues Gallery tem
  para vilões).
- **Integração com fontes de imagem confiáveis** — banco de imagens médicas com direitos de uso
  claros (equivalente à Marvel API do Rogues Gallery). Requer avaliação de fontes antes de
  implementar (ver [06 — Decisões Técnicas](06-decisoes-tecnicas.md)).
- **Busca por sistema do corpo como filtro dedicado** — hoje "órgãos/sistemas afetados" entra na
  busca textual geral; um filtro estruturado (como o de categoria) exigiria modelar sistemas do
  corpo como entidade própria.
- **Busca tolerante a acentuação** — limitação atual do `LIKE` do SQLite (ver 06).
- **Autocomplete de sintomas no formulário** — `GET /api/disease/symptoms` já lista os sintomas
  cadastrados; falta usá-lo para sugestão ao digitar no formulário.
- **Ordenação customizada de doenças dentro de uma coleção** (hoje é por ordem de inclusão).
- **Autenticação/múltiplos usuários** — favoritos e coleções por usuário, não globais.
- **Migrations do EF Core** — troca do `EnsureCreated` quando o schema estabilizar.
- **Deploy** (Docker, Render/Vercel) — pendente de validação do MVP.
- **Migração para repositório próprio** — objetivo declarado de longo prazo.
