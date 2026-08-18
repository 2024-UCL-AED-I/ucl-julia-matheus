# 04 — Endpoints da API

Base local: `http://localhost:5199`. Swagger disponível em `/swagger` (apenas em Development).

## `DiseaseController` — `/api/disease`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/disease` | Lista doenças. Query params opcionais: `busca`, `categoria` (slug), `sintoma`, `transmissao`, `favoritos=true` |
| GET | `/api/disease/categories` | Lista todas as categorias cadastradas |
| GET | `/api/disease/symptoms` | Lista todos os nomes de sintomas cadastrados (autocomplete) |
| GET | `/api/disease/{id}` | Ficha completa de uma doença |
| POST | `/api/disease` | Cria doença (`DiseaseFormDto`) |
| PUT | `/api/disease/{id}` | Atualiza doença (substitui categorias e sintomas) |
| DELETE | `/api/disease/{id}` | Exclui doença |
| PATCH | `/api/disease/{id}/favorite` | Alterna favorito |
| POST | `/api/disease/{id}/images` | Upload de imagem (`multipart/form-data`: `file`, `tipo`, `legenda`) |
| DELETE | `/api/disease/{id}/images/{imageId}` | Remove imagem |
| POST | `/api/disease/{id}/references` | Adiciona referência/fonte |
| DELETE | `/api/disease/{id}/references/{refId}` | Remove referência |

`busca` cobre nome, nome científico, outros nomes, agente causador, forma de transmissão, órgãos
afetados e nomes de sintomas — suficiente para os casos pedidos no MVP sem precisar de busca
semântica. A comparação usa `EF.Functions.Like` (case-insensitive para ASCII no SQLite); ver nota
em [06 — Decisões Técnicas](06-decisoes-tecnicas.md) sobre a limitação com acentuação.

## `CollectionController` — `/api/collection`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/collection` | Lista coleções (com as doenças de cada uma) |
| GET | `/api/collection/{id}` | Detalhe de uma coleção |
| POST | `/api/collection` | Cria coleção (`CollectionFormDto`: `nome`, `descricao`) |
| PUT | `/api/collection/{id}` | Atualiza nome/descrição |
| DELETE | `/api/collection/{id}` | Exclui coleção (não exclui as doenças) |
| PATCH | `/api/collection/{id}/favorite` | Alterna coleção favorita |
| POST | `/api/collection/{id}/diseases/{diseaseId}` | Adiciona doença à coleção |
| DELETE | `/api/collection/{id}/diseases/{diseaseId}` | Remove doença da coleção |

## Formato de erro

Respostas de erro seguem o padrão do ASP.NET Core (`400`/`404` com corpo JSON simples, ex.
`{ "mensagem": "..." }` em validações específicas, ou vazio para `404` de recurso não encontrado).

## Autenticação

Nenhuma no MVP — todas as rotas são públicas. Favoritos e coleções são globais à instância do
banco (não há conceito de usuário). Ver [06 — Decisões Técnicas](06-decisoes-tecnicas.md).
