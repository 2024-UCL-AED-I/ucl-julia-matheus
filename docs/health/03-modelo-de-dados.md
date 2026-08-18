# 03 — Modelo de Dados

## Entidades

```
Disease ─┬─< DiseaseSymptom >─ Symptom
         ├─< DiseaseImage
         ├─< DiseaseReference
         ├──< (many-to-many) >── DiseaseCategory
         └─< CollectionDisease >─ Collection
```

### `Disease`

Entidade central. Campos agrupados em:

- **Identificação**: `Nome`, `NomeCientifico`, `OutrosNomes`, `Especialidade`.
- **Informações**: `DescricaoResumida`, `Origem`, `Causa`, `AgenteCausador`, `FatoresDeRisco`,
  `FormaTransmissao`, `OrgaosSistemasAfetados`, `MetodosDiagnostico`, `Tratamento`, `Prevencao`,
  `Complicacoes`, `Prognostico` — todos texto livre (`string?`), preenchidos a partir das fontes
  em `DiseaseReference`.
- **Indicadores qualitativos**: `Gravidade`, `Transmissibilidade`, `RiscoComplicacoes`,
  `Mortalidade`, `Curabilidade`, `Prevenibilidade`, `DisponibilidadeTratamento` — todos enums
  (ver abaixo) + `NotaIndicadores` (texto livre contextualizando os indicadores daquela doença
  específica).
- `IsFavorito` (bool) — favorito é um campo direto na doença, não uma entidade `Favorite`
  separada. Ver justificativa em [06 — Decisões Técnicas](06-decisoes-tecnicas.md).

### `DiseaseCategory`

Tabela própria (não enum fixo) para permitir adicionar categorias novas sem alterar código nem
gerar migration de schema. Relação **many-to-many** com `Disease` (uma doença pode ser, por
exemplo, autoimune E metabólica — caso do Diabetes tipo 1 no seed).

### `Symptom` / `DiseaseSymptom`

`Symptom` é reutilizável entre doenças (permite buscar "doenças que causam fadiga"). A associação
é a entidade explícita `DiseaseSymptom`, que carrega um dado extra por par doença-sintoma: a
`Frequencia` (texto livre — "Muito comum", "Ocasional"...), que não faz sentido armazenar no
`Symptom` em si (frequência é específica à doença).

### `DiseaseImage`

Imagem associada à doença. `Url` pode ser relativa (upload manual, servida de
`wwwroot/images/diseases/`) ou absoluta (fonte externa, ver `06`). Campos `FonteNome`/`FonteUrl`
guardam a atribuição — importante para direitos de uso de imagens médicas.

### `DiseaseReference`

Fonte/referência médica: `Titulo`, `Instituicao`, `Url`, `DataConsulta`, `DataRevisaoConteudo`
(ambas `DateOnly?`). Uma doença pode ter várias.

### `Collection` / `CollectionDisease`

Agrupamento livre criado pelo usuário ("Doenças para prova de Microbiologia"). `CollectionDisease`
é a associação explícita (permite guardar `AdicionadoEm` e evoluir para ordenação customizada no
futuro sem quebrar o modelo).

## Indicadores qualitativos — por que não são números

`Models/Enums.cs` define sete indicadores, cada um como um enum de poucos valores textuais (ex.:
`Severity { Leve, Moderada, Grave, Variavel }`). **Deliberadamente não são notas numéricas**
(tipo "gravidade: 7/10"): não existe uma forma cientificamente válida de resumir gravidade,
transmissibilidade, mortalidade etc. em um único número — essas grandezas variam com o paciente,
o contexto epidemiológico, o acesso a tratamento, entre outros fatores, e uma nota numérica sem
metodologia por trás transmitiria falsa precisão. Por isso:

- Cada indicador é uma classificação textual de poucos níveis.
- Cada ficha tem um campo `NotaIndicadores` — texto livre que contextualiza os indicadores
  *daquela* doença (ex.: para Dengue, explica que a gravidade varia muito entre casos leves e
  dengue grave).
- No frontend (`src/lib/indicators.ts`), cada valor de enum mapeia para um rótulo em português e
  um nível de 1 a 4 usado **apenas como recurso visual** (comprimento de barra), nunca exposto
  como número — sempre acompanhado do rótulo textual.

## Persistência

Igual ao Rogues Gallery: EF Core + SQLite, schema criado via `Database.EnsureCreatedAsync()` (sem
migrations) — adequado para o estágio de MVP, onde o schema ainda muda com frequência. Ver
[06 — Decisões Técnicas](06-decisoes-tecnicas.md) para quando migrar para Migrations.
