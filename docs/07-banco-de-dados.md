# 07 — Dados do Sistema

O projeto não utiliza banco de dados relacional. A persistência é feita por meio de dois arquivos:

---

## Arquivo 1: `lista_vilao.json` (catálogo de vilões)

**Localização:** Raiz do repositório (`C:\Temp\ucl-julia-matheus\lista_vilao.json`)

**Formato:** Array JSON com objetos representando vilões.

**Total de registros:** 20 vilões.

### Schema do objeto vilão

```json
{
  "nome_vilao": "string",       // Nome do personagem (ex: "Duende Verde")
  "nome": "string",             // Nome civil (ex: "Norman Osborn")
  "idade": "string",            // Faixa etária descritiva
  "ocupacao": "string",         // Profissão/ocupação
  "superpoderes": ["string"],   // Array de strings com os poderes
  "informacoes_do_vilao": {     // ⚠️ NÃO MAPEADO na classe C# — ignorado na leitura
    "equipamentos": "string",
    "fraquezas": "string"
  },
  "extras": {                   // Mapeado para class_vilao.Extras
    "formacao": "string",
    "relacoes": "string",
    "curiosidades": "string"
  }
}
```

### Mapeamento JSON → classe C#

| Campo JSON | Propriedade C# | Mapeado? |
|------------|---------------|----------|
| `nome_vilao` | `class_vilao.nome_do_vilao` | ✅ |
| `nome` | `class_vilao.nome` | ✅ |
| `idade` | `class_vilao.idade` | ✅ |
| `ocupacao` | `class_vilao.ocupacao` | ✅ |
| `superpoderes` | `class_vilao.PoderesString` | ✅ |
| `informacoes_do_vilao` | *(nenhuma)* | ❌ Ignorado |
| `extras.formacao` | `class_vilao.extras.formacao` | ✅ |
| `extras.relacoes` | `class_vilao.extras.relacoes` | ✅ |
| `extras.curiosidades` | `class_vilao.extras.curiosidades` | ✅ |

> **Observação:** Os campos `equipamentos` e `fraquezas` existem no JSON mas não são lidos pelo programa. Esses dados são perdidos em tempo de execução.

### Lista de vilões cadastrados

| # | Nome do Vilão | Nome Civil |
|---|--------------|------------|
| 1 | Duende Verde | Norman Osborn |
| 2 | Doutor Octopus | Otto Octavius |
| 3 | Venom | Eddie Brock |
| 4 | Lagarto | Dr. Curt Connors |
| 5 | Electro | Max Dillon |
| 6 | Abutre | Adrian Toomes |
| 7 | Homem Areia | Flint Marko (William Baker) |
| 8 | Mystério | Quentin Beck |
| 9 | Rino | Aleksei Sytsevich |
| 10 | Chacal | Dr. Miles Warren |
| 11 | Escorpião | Mac Gargan |
| 12 | Camaleão | Dmitri Smerdyakov |
| 13 | Rei do Crime | Wilson Fisk |
| 14 | Shocker | Herman Schultz |
| 15 | Gata Negra | Felicia Hardy |
| 16 | Kraven, o Caçador | Sergei Kravinoff |
| 17 | Morbius | Dr. Michael Morbius |
| 18 | Duende Macabro | Roderick Kingsley (entre outros) |
| 19 | Carnificina | Cletus Kasady |
| 20 | Data Mestre | André Ribeiro *(personagem fictício — o professor)* |

---

## Arquivo 2: Relatório `.txt` no Desktop

**Localização:** `%USERPROFILE%\Desktop\Relatório Spider-Man's Rogues Gallery.txt`

**Formato:** Texto livre, gerado pelo programa.

**Propósito duplo (e problemático):**
1. Salvar o relatório de vilões favoritos para o usuário ler.
2. Servir como **mecanismo de persistência** dos favoritos entre sessões — ao iniciar, o programa tenta reler esse arquivo para reconstruir a lista de favoritos.

### Formato do relatório gerado

```
Você tem N vilões Favoritados!!

-----------------------------------------------------------------------------------------------------------------------

Numero:1
Nome do Vilão: <nome_vilao>.
Nome: <nome>.
Idade: <idade>.
Ocupação: <ocupacao>.
Formação: <formacao>.
Relações: <relacoes>.
Curiosidades: <curiosidades>.
Poderes:<poder1>,<poder2>.

-----------------------------------------------------------------------------------------------------------------------

Numero:2
...
```

### Como o programa lê o relatório ao iniciar

Ao iniciar, `PreencheListaVilao.list_vilao_favoritados()` faz uma leitura linha a linha e extrai o nome do vilão da linha que começa com `"Nome do Vilão:"`. Divide pelo caractere `:`, pega a segunda parte, remove espaços e o ponto final.

**Fragilidade:** Se o nome do vilão contiver `:` (como "Kraven, o Caçador" — não contém, mas poderia), o `Split(":")` quebraria o parsing. Além disso, qualquer edição manual no arquivo pode corromper a leitura.
