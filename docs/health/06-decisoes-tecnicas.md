# 06 — Decisões Técnicas

Decisões pequenas e reversíveis tomadas durante o MVP, sem parar para confirmar com o usuário
(conforme combinado), registradas aqui para revisão posterior.

## Sem autenticação/usuários no MVP

Favoritos e coleções são globais à instância do app — não há login. Justificativa: o Rogues
Gallery original também não tem autenticação (favorito é um campo simples em `Vilao`); manter o
mesmo modelo evita introduzir complexidade (contas, sessões, autorização) antes de haver uma
necessidade real validada. Quando o Health Atlas ganhar múltiplos usuários reais, `IsFavorito`
deve virar uma entidade `Favorite` própria vinculada a um usuário, e `Collection` ganhar
`OwnerId`.

## `IsFavorito` como campo, não entidade `Favorite`

O prompt original sugeria uma entidade `Favorite` separada. Optamos por um campo `bool
IsFavorito` direto em `Disease` — mesma solução do Rogues Gallery (`Vilao.IsFavorito`). Sem
usuários, uma entidade `Favorite` só adicionaria uma tabela sem trazer benefício (seria
essencialmente `{ Id, DiseaseId }`, redundante com o próprio `Disease.Id`). Reversível: se/quando
houver usuários, é uma migration para extrair o campo em tabela própria.

## Indicadores qualitativos (texto), nunca métricas numéricas

Ver detalhamento em [03 — Modelo de Dados](03-modelo-de-dados.md). Decisão não-reversível no
sentido de que é uma diretriz de conteúdo, não só técnica: o pedido explícito foi "não invente
métricas médicas". Enums com poucos valores textuais + nota de contexto por doença.

## `EnsureCreated` em vez de EF Core Migrations

Mesma escolha do `RoguesGallery.Api`. Adequado enquanto o schema muda a cada iteração do MVP —
Migrations adicionam cerimônia (gerar, revisar, aplicar) sem benefício até o schema estabilizar.
**Ponto de atenção para evolução**: ao aproximar-se de produção com dados reais que precisem ser
preservados entre deploys, migrar para `dotnet ef migrations` é necessário — `EnsureCreated` não
gera scripts de alteração incremental de schema.

## Categorias em tabela própria, com relação many-to-many

Doenças podem pertencer a mais de uma categoria (ex.: Diabetes tipo 1 é autoimune E metabólica).
Um enum fixo de categoria única não representaria isso e exigiria alterar código para adicionar
categorias novas. Tabela + many-to-many resolve os dois problemas.

## Busca via `EF.Functions.Like`, não `string.Contains`

Descoberto durante testes manuais: o provider SQLite do EF Core traduz `string.Contains` para
`instr()`, que é **case-sensitive** — uma busca por "febre" (minúsculo) não encontrava sintomas
cadastrados como "Febre alta". Trocado para `EF.Functions.Like` (SQLite `LIKE`, case-insensitive
para ASCII). **Limitação conhecida**: não cobre variação de acentuação (buscar "febril" sem
acento não normaliza acentos) — aceitável para o MVP, listado em funcionalidades planejadas.

## Symptom deduplicado no seed

Vários sintomas se repetem entre doenças diferentes (ex.: "Fadiga" aparece em Tuberculose,
Diabetes tipo 1 e Anemia falciforme). O seed original criava uma instância de `Symptom` por
doença, o que violava a constraint de unicidade de `Symptom.Nome` ao salvar. Corrigido
deduplicando por nome antes do `SaveChangesAsync` (ver `SeedData.SeedAsync`).

## Imagens: só upload manual no MVP

A arquitetura já prevê fontes externas confiáveis (`DiseaseImage.FonteNome`/`FonteUrl`, URLs
absolutas aceitas por `resolveImageUrl`), mas a integração automática com bancos de imagens
médicas (equivalente à Marvel API do Rogues Gallery) não foi implementada — evita usar imagens
sem checagem de licença/direito de uso antes de haver uma fonte específica avaliada e aprovada.

## Portas dedicadas (5199 / 5174)

Para permitir rodar Rogues Gallery e Health Atlas ao mesmo tempo durante o desenvolvimento sem
conflito de porta.

## Sem Docker/deploy para o Health Atlas ainda

O Rogues Gallery tem `Dockerfile` e configuração de deploy (Render/Vercel). O Health Atlas, por
ora, é local-only — deploy fica para quando o MVP for validado e a decisão de repositório próprio
for tomada (ver [09 — Histórico da Branch](09-historico-da-branch.md)).
