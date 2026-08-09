# 08 — Pontos de Melhoria

> Este documento registra problemas técnicos, inconsistências, riscos e oportunidades de modernização encontrados na análise do projeto. **Nenhuma alteração foi feita no código** — é apenas um registro para guiar as próximas etapas.

---

## 🐛 Bugs confirmados

### B1 — `FormatException` ao pesquisar vilão por nome (`PesquisaVilao.cs:23`)

**Arquivo:** `Menu/PesquisaVilao.cs`, linha 23  
**Descrição:** Após a busca por nome (que pode ter sucesso ou não), o código tenta executar `int.Parse(nome_do_vilao)` incondicionalmente. Se o usuário digitou um nome (texto), `int.Parse` lança `FormatException` não tratada e o programa quebra.

```csharp
// Problema: int.Parse é chamado mesmo quando nome_do_vilao é texto
if (int.Parse(nome_do_vilao) <= list_viloes.Count)
```

**Impacto:** Alto — quebra a funcionalidade principal do programa toda vez que o usuário busca por nome.

---

### B2 — Mesma `FormatException` ao excluir vilão (`Excluir_vilao_da_lista.cs:25`)

**Arquivo:** `Menu/Excluir_vilao_da_lista.cs`, linha 25  
**Descrição:** Problema idêntico ao B1 — `int.Parse` sem verificação prévia de se a entrada é um número.

**Impacto:** Alto.

---

### B3 — Índice incorreto no filtro de poderes (`FiltraPoder.cs:55`)

**Arquivo:** `Menu/FiltraPoder.cs`, linha 55  
**Descrição:** A lista de poderes é exibida com numeração a partir de 1 (`1- Força sobre-humana`, `2- Agilidade...`), mas o acesso à lista usa o índice digitado diretamente sem subtrair 1:

```csharp
if(pode == ListaPoderesString[PoderEscolhido])  // deveria ser [PoderEscolhido - 1]
```

**Impacto:** Médio (funcionalidade desativada, mas o bug existiria ao reativá-la) — selecionaria sempre o poder seguinte ao desejado, ou lançaria `IndexOutOfRangeException` para o último poder da lista.

---

### B4 — Dupla exibição ao buscar por número (`PesquisaVilao.cs`)

**Arquivo:** `Menu/PesquisaVilao.cs`  
**Descrição:** Se a entrada for um número, o código encontra o vilão pela busca por nome (falha, `vilaoEncontrado = null`), mas depois entra no `if` do `int.Parse` e exibe os detalhes novamente. Isso pode resultar na exibição duplicada dos detalhes do vilão — ou em nenhuma exibição se `vilaoEncontrado` ainda for `null` e o código de favoritar referenciá-lo.

---

### B5 — Condição invertida em `LimparLista` (`Gera_Relatorio.cs:66`)

**Arquivo:** `Menu/Gera_Relatorio.cs`, linha 66  
**Descrição:** A condição para mostrar o diálogo de confirmação é:

```csharp
if (listaViloes.Count > 0 || File.Exists(filePath) == false)
```

A intenção parece ser mostrar o diálogo quando há algo para limpar (lista não vazia **ou** arquivo existe). A lógica atual, porém, mostra o diálogo quando a lista tem itens **OU quando o arquivo não existe**, o que significa que o diálogo é exibido mesmo quando há algo a ser limpo *somente* no arquivo — mas a condição do `else` (`Texto_ListaVazia`) é chamada quando a lista está vazia **E** o arquivo existe, que é exatamente quando deveria oferecer a opção de limpar o relatório.

---

### B6 — `Exibi_lista` lê o arquivo sem usar o conteúdo (`Menu.cs:32`)

**Arquivo:** `Menu/Menu.cs`, linha 32  
**Descrição:** O método `Exibi_lista` abre e lê o arquivo `.txt` do Desktop em uma variável local (`ConteudoDoTxt`) dentro de um bloco `try`, mas o conteúdo nunca é utilizado. É código morto com custo de I/O desnecessário.

```csharp
string ConteudoDoTxt = File.ReadAllText(filePath); // nunca usada
```

---

### B7 — Leitura do JSON em campo estático na inicialização da classe (`PreencheListaVilao.cs:14`)

**Arquivo:** `Controladores/PreencheListaVilao.cs`, linha 14  
**Descrição:** O arquivo JSON é lido em um campo estático inicializado na declaração:

```csharp
static string jsonString = File.ReadAllText(caminho_do_arquivojson);
```

Qualquer exceção (arquivo não encontrado, permissão negada) ocorre no momento em que a classe é referenciada pela primeira vez, antes mesmo de entrar no `Main`. A mensagem de erro é genérica e o programa encerra abruptamente sem chance de tratamento.

---

## ⚠️ Riscos e fragilidades

### R1 — Caminho do JSON hardcoded com caminho relativo

**Arquivo:** `Controladores/PreencheListaVilao.cs`, linha 13  
O caminho `..\..\..\..\lista_vilao.json` depende da estrutura de pastas do projeto em modo de desenvolvimento (4 níveis acima do executável gerado no `bin/Debug/net8.0/`). Se o executável for publicado ou movido, o programa não funcionará.

---

### R2 — Relatório salvo fixamente na Área de Trabalho do Windows

O programa só funciona em ambientes onde existe uma Área de Trabalho (`Environment.SpecialFolder.Desktop`). Em servidores, contêineres Docker ou sistemas Linux, o caminho seria inválido.

---

### R3 — Lista de favoritos depende do formato do relatório `.txt`

A reconstrução da lista de favoritos ao iniciar o programa depende do parsing frágil de um arquivo de texto com formato livre. Qualquer alteração manual ou geração de relatório com formato ligeiramente diferente poderia impedir a leitura correta dos favoritos.

---

### R4 — Recursão no `default` do menu (`Program.cs:68`)

```csharp
default:
    Inicio.Texto_opcaoInvalida();
    MenuPrincipal();  // chamada recursiva
    break;
```

Cada opção inválida empilha um novo frame de chamada. Com muitas entradas inválidas seguidas, o programa pode lançar `StackOverflowException`.

---

### R5 — `int.Parse(Console.ReadLine()!)` sem tratamento de exceção no loop principal

**Arquivo:** `Program.cs`, linha 38  
Se o usuário digitar texto no menu principal (em vez de um número), `int.Parse` lança `FormatException` não tratada e o programa encerra inesperadamente.

---

## 🗑️ Código legado e morto

### L1 — Método `ListaPoderes()` comentado em `PreencheListaVilao.cs`

Linhas 71–112 de `Controladores/PreencheListaVilao.cs` contêm um método inteiramente comentado que tentava construir a lista de superpoderes via parsing manual de linhas do JSON. Foi substituído pelo uso de `System.Text.Json`, mas o código comentado permanece.

---

### L2 — Classe `LimparLista` vazia em `Menu/LimparLista.cs`

A classe `LimparLista` não possui nenhuma implementação. A funcionalidade que deveria estar aqui foi implementada em `Gera_Relatorio.LimparLista()`. O arquivo é um stub de planejamento que nunca foi desenvolvido nem removido.

---

### L3 — `case 6` (FiltraPoder) comentado no menu

```csharp
//case 6:
//    FiltraPoder filtraPoder = new ();
//    filtraPoder.executar(list_viloes);
//   break;
```

A funcionalidade foi desativada, mas o código da classe `FiltraPoder` permanece funcional (com o bug do índice — ver B3). Não está claro se a intenção é reativar no futuro ou remover.

---

### L4 — `SuperPoder.descricao` nunca preenchido

A propriedade `descricao` da classe `SuperPoder` existe no modelo mas nunca é preenchida em nenhuma parte do código — nem no construtor, nem na leitura do JSON. O JSON também não possui esse campo.

---

### L5 — `Newtonsoft.Json.dll` no repositório

A DLL do Newtonsoft.Json está na pasta `bin/Debug/net8.0/`, que deveria ser ignorada pelo `.gitignore`. Provavelmente foi commitada antes de o `.gitignore` ser configurado corretamente. A biblioteca não é usada no código atual.

---

### L6 — Imports não utilizados em vários arquivos

- `System.Linq` importado em `Controladores/PreencheListaVilao.cs` e `Menu/FiltraPoder.cs` — não há chamadas a métodos LINQ no código ativo.
- `System.Globalization` importado em `PreencheListaVilao.cs` — utilizado apenas no código comentado.
- `System.Text` e `System.Threading.Tasks` importados em `Menu/LimparLista.cs` (classe vazia).

---

## 🏗️ Inconsistências de design

### D1 — Namespace não corresponde à pasta física

`TEXTOS.cs` está em `Controladores/` mas declara `namespace Spider_Man_s_Rogues_Gallery.Apresentação`. Isso gera confusão entre a organização física e a lógica.

---

### D2 — Convenção de nomenclatura inconsistente

O projeto mistura diferentes estilos:
- Classes com `snake_case`: `class_vilao`, `Excluir_vilao_da_lista`
- Classes com `PascalCase`: `SuperPoder`, `PreencheListaVilao`, `FiltraPoder`
- Métodos com `camelCase`: `executar()` (em `FiltraPoder`)
- Métodos com `PascalCase`: `Executar()` (nos outros)
- Propriedades: `nome_do_vilao` (snake_case), `Nome` (PascalCase), `PoderesString` (PascalCase misto)

A convenção C# recomenda `PascalCase` para classes, métodos e propriedades públicas, e `camelCase` para campos privados.

---

### D3 — Responsabilidade misturada em `Gera_Relatorio`

A classe `Gera_Relatorio` implementa tanto a geração do relatório (opção 4) quanto a limpeza da lista (opção 5). Seriam responsabilidades distintas.

---

### D4 — `Program.cs` com função local e listas em escopo compartilhado

As duas listas principais (`list_viloes` e `list_vilao_favoritados`) são variáveis locais do método `Main`, mas são passadas por referência para todas as classes de menu. Isso funciona, mas dificulta a escalabilidade — qualquer nova funcionalidade precisa receber essas listas como parâmetro.

---

## ✅ O que funciona bem (pontos positivos a preservar)

- A separação em pastas `Classes/`, `Controladores/` e `Menu/` indica uma intenção clara de organização por responsabilidade.
- O uso de herança (`Menu → TEXTOS`) para reutilizar métodos de UI é uma boa ideia, mesmo que a hierarquia possa ser simplificada.
- O JSON é um formato adequado para o catálogo de dados; o uso de `System.Text.Json` com `[JsonPropertyName]` é moderno e correto.
- A propriedade calculada `ConteudoRelatorio` em `class_vilao` é um bom padrão.
- O método estático `SuperPoder.CriarListaDeSuperPoderes` é limpo e reutilizável.
- O easter egg é um toque pessoal simpático que vale preservar. 🕷️

---

## 🚀 Sugestões para as próximas etapas de modernização

> *Apenas sugestões — a decisão de o que priorizar é sua.*

1. **Corrigir os bugs críticos** (B1, B2, B5) — usar `int.TryParse` em vez de `int.Parse` e adicionar tratamento adequado.
2. **Padronizar a nomenclatura** conforme as convenções do C# (PascalCase para classes, métodos e propriedades públicas).
3. **Remover código morto** (L1, L2, L4, L5, L6) para reduzir ruído.
4. **Separar persistência do relatório** da lógica de reconstrução dos favoritos — usar um arquivo dedicado (ex: `favoritos.json`) em vez de parsear o relatório `.txt`.
5. **Mover o caminho do JSON** para um arquivo de configuração ou variável de ambiente, em vez de hardcoded.
6. **Adicionar tratamento de exceções** no loop principal para que erros de entrada não encerrem o programa.
7. **Reativar e corrigir `FiltraPoder`** — é uma funcionalidade interessante que só precisa de ajuste no índice.
8. **Adicionar testes unitários** — ao menos para as classes de modelo e para `PreencheListaVilao`.
9. **Considerar persistência com JSON** para os favoritos, ao invés de depender do formato do relatório `.txt`.
10. **Mapear `informacoes_do_vilao`** (equipamentos e fraquezas) na classe `class_vilao` — os dados existem no JSON mas são descartados.
