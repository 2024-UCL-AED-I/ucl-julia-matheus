# 03 — Estrutura do Projeto

## Visão geral das pastas

```
ucl-julia-matheus/                          ← raiz do repositório Git
│
├── .gitignore                              ← padrão Visual Studio
├── LICENSE
├── README.md                              ← apenas "Amigões da Vizinhança"
├── lista_vilao.json                       ← dados dos vilões (catálogo)
│
├── docs/                                  ← documentação (criada agora)
│
└── Spider-Man's Rogues Gallery/           ← pasta do projeto C#
    │
    ├── Spider-Man's Rogues Gallery.sln    ← solution Visual Studio (VS 2022 v17)
    ├── Spider-Man's Rogues Gallery.csproj ← projeto C# (.NET 8, console app)
    ├── Program.cs                         ← ponto de entrada da aplicação
    │
    ├── Classes/                           ← modelos de domínio
    │   ├── Class_vilao.cs
    │   └── SuperPoder.cs
    │
    ├── Controladores/                     ← lógica de leitura de dados e textos
    │   ├── PreencheListaVilao.cs
    │   └── TEXTOS.cs
    │
    ├── Menu/                              ← telas/ações do menu principal
    │   ├── Menu.cs
    │   ├── PesquisaVilao.cs
    │   ├── Exibir_lista_de_viloes_favoritos.cs
    │   ├── Excluir_vilao_da_lista.cs
    │   ├── Gera_Relatorio.cs
    │   ├── LimparLista.cs                 ← STUB VAZIO (não usado)
    │   └── FiltraPoder.cs                 ← funcionalidade DESATIVADA no menu
    │
    ├── bin/                               ← saída compilada (ignorada pelo .gitignore)
    └── obj/                               ← artefatos de build (ignorados pelo .gitignore)
```

---

## Descrição de cada arquivo de código-fonte

### `Program.cs`
Ponto de entrada da aplicação. Contém o método `Main` e define a função local `MenuPrincipal()`.

Responsabilidades:
- Instanciar `PreencheListaVilao` e carregar as duas listas (`list_viloes` e `list_vilao_favoritados`).
- Exibir o slogan inicial com `TEXTOS.Texto_Slogan()`.
- Executar o loop principal do menu via `switch/case` com a função local `MenuPrincipal()`.
- Mapear cada opção numérica para a classe responsável.

---

### `Classes/Class_vilao.cs`
Modelo principal de dados. Representa um vilão do catálogo.

**Classe:** `class_vilao` (namespace `Spider_Man_s_Rogues_Gallery.Classes`)

| Membro | Tipo | Descrição |
|--------|------|-----------|
| `nome_do_vilao` | `string?` | Nome do personagem vilão (ex: "Duende Verde") |
| `nome` | `string?` | Nome civil (ex: "Norman Osborn") |
| `idade` | `string?` | Descrição textual da idade |
| `ocupacao` | `string?` | Profissão/ocupação |
| `extras` | `Extras?` | Objeto aninhado com formação, relações e curiosidades |
| `PoderesString` | `List<string>` | Lista de poderes como strings puras (vinda do JSON) |
| `ListaPoderes` | `List<SuperPoder>?` | Lista de objetos `SuperPoder` (montada no construtor) |
| `ConteudoRelatorio` | `string` (get) | Formata os dados para o arquivo de relatório |

**Classe aninhada:** `class_vilao.Extras`

| Membro | Tipo | Descrição |
|--------|------|-----------|
| `formacao` | `string?` | Formação acadêmica/profissional do vilão |
| `relacoes` | `string?` | Relações importantes do personagem |
| `curiosidades` | `string?` | Curiosidades sobre o vilão |

**Método:** `Exibir_detalhes_do_vilao()` — imprime todos os campos no console.

> **Observação:** O JSON também contém a chave `"informacoes_do_vilao"` (com equipamentos e fraquezas), mas esse campo **não está mapeado** na classe `class_vilao` e é silenciosamente ignorado na desserialização.

---

### `Classes/SuperPoder.cs`
Modelo de superpoder.

**Classe:** `SuperPoder` (namespace `Spider_Man_s_Rogues_Gallery.Classes`)

| Membro | Tipo | Descrição |
|--------|------|-----------|
| `Nome` | `string` | Nome do superpoder |
| `descricao` | `string?` | Descrição (nunca preenchida no projeto atual) |

**Método estático:** `CriarListaDeSuperPoderes(List<string> nomes)` — converte uma lista de strings em uma lista de objetos `SuperPoder`.

> **Observação:** O campo `descricao` existe na classe mas nunca é utilizado ou preenchido em nenhuma parte do código.

---

### `Controladores/PreencheListaVilao.cs`
Responsável por carregar dados do disco para a memória.

**Classe:** `PreencheListaVilao` (namespace `Spider_Man_s_Rogues_Gallery.Controladores`)

| Membro | Descrição |
|--------|-----------|
| `caminho_do_arquivojson` (estático) | Caminho relativo para `lista_vilao.json` (`..\..\..\..\lista_vilao.json`) — hardcoded |
| `jsonString` (estático) | Conteúdo do JSON lido na **inicialização da classe** (campo estático com leitura imediata) |
| `Viloes_em_json()` | Desserializa o JSON e retorna `List<class_vilao>` |
| `list_vilao_favoritados()` | Lê o `.txt` do Desktop, extrai nomes de vilões e retorna a lista de favoritos |

> **Observação:** O arquivo JSON é lido com `File.ReadAllText` diretamente no campo estático, o que significa que qualquer erro na leitura ocorre **no momento em que a classe é carregada** (antes mesmo de entrar no `Main`).

> **Código legado comentado:** Há um método `ListaPoderes()` inteiramente comentado no arquivo. Tratava-se de uma implementação anterior que tentava construir a lista de superpoderes diretamente via parsing de linha do JSON, antes de existir a desserialização via `System.Text.Json`.

---

### `Controladores/TEXTOS.cs`
Centraliza todas as mensagens de texto e ASCII art exibidas no console.

**Classe:** `TEXTOS` (namespace `Spider_Man_s_Rogues_Gallery.Apresentação`)

| Método | Descrição |
|--------|-----------|
| `Texto_Slogan()` | Exibe o título "Spider-Man's Rogues Gallery" em ASCII art + arte do Homem-Aranha |
| `Texto_EasterEgg()` | Mensagem secreta dos desenvolvedores |
| `Texto_Encerra_Programa()` | Mensagem de despedida ao sair |
| `Texto_opcaoInvalida()` | Mensagem quando a opção digitada não existe |
| `TextoDoMenuPrincipal()` | Renderiza o menu dinâmico com borda `===` |
| `Texto_slogan_EasterEgg()` | ASCII art adicional exibida no easter egg |
| `Texto_ListaVazia()` | Mensagem quando a lista de favoritos está vazia |

---

### `Menu/Menu.cs`
Classe base para todas as telas de funcionalidade.

**Classe:** `Menu` herda de `TEXTOS` (namespace `Spider_Man_s_Rogues_Gallery.Menu`)

| Método | Descrição |
|--------|-----------|
| `finaliza_funcao()` | Aguarda tecla e limpa o console, voltando ao fluxo anterior |
| `Exibir_titulo_funcao(string titulo)` | Imprime o título com borda de asteriscos |
| `Exibi_lista(List<class_vilao> lista)` | Imprime a lista de vilões numerada; exibe mensagem se vazia |

> **Observação:** `Exibi_lista` tenta ler o arquivo `.txt` do Desktop, mas o conteúdo lido **não é usado para nada** — a variável `ConteudoDoTxt` é declarada dentro do `try` e descartada imediatamente. Provavelmente é um resíduo de uma versão anterior do código.

---

### `Menu/PesquisaVilao.cs`
Implementa a opção 1 do menu: pesquisar e exibir detalhes de um vilão.

**Classe:** `PesquisaVilao` herda de `Menu`

**Método:** `Executar(List<class_vilao> list_viloes, List<class_vilao> list_vilao_favoritados)`

> **Bug identificado:** Ao receber a entrada do usuário, o código tenta primeiro a busca por nome (`Find` com `OrdinalIgnoreCase`) e, se encontrar, exibe os detalhes. Em seguida, **sem verificar se a busca por nome foi bem-sucedida**, tenta também interpretar a entrada como número inteiro com `int.Parse()`. Isso causa uma `FormatException` se o usuário digitou texto, e comportamento duplo (exibe duas vezes) se a entrada for um número válido.

---

### `Menu/Exibir_lista_de_viloes_favoritos.cs`
Implementa a opção 2 do menu: exibir favoritos.

**Classe:** `Exibir_lista_de_viloes_favoritos` herda de `Menu`

**Método:** `Executar(List<class_vilao> list_vilao_favoritados)` — delega para `Exibi_lista` e chama `finaliza_funcao`.

---

### `Menu/Excluir_vilao_da_lista.cs`
Implementa a opção 3 do menu: remover um vilão dos favoritos.

**Classe:** `Excluir_vilao_da_lista` herda de `Menu`

**Método:** `Executar(List<class_vilao> list_vilao_favoritados, List<class_vilao> list_viloes)`

> **Bug identificado:** Lógica de busca similar ao `PesquisaVilao` — tenta busca por nome e depois por número sem um `else` entre eles. Se o vilão for removido pela busca por nome, o código ainda tenta fazer `int.Parse` da entrada, podendo lançar exceção. Além disso, a condição `if (int.Parse(nome) <= list_vilao_favoritados.Count)` usa o tamanho da lista **depois** que o item pode já ter sido removido.

---

### `Menu/Gera_Relatorio.cs`
Implementa as opções 4 e 5 do menu: gerar e limpar relatório.

**Classe:** `Gera_Relatorio` herda de `Menu`

| Membro | Descrição |
|--------|-----------|
| `desktopPath` (get) | Retorna `Environment.GetFolderPath(SpecialFolder.Desktop)` |
| `filePath` (get) | Monta o caminho completo do arquivo `.txt` no Desktop |
| `Executar(List<class_vilao>)` | Limpa o relatório existente, grava novamente com todos os favoritos |
| `Limpar_Relatorio()` | Sobrescreve o arquivo com `string.Empty` |
| `LimparLista(List<class_vilao>)` | Opção 5: pede confirmação, limpa a lista em memória e o arquivo |

---

### `Menu/FiltraPoder.cs`
Funcionalidade de filtrar vilões por superpoder — **DESATIVADA** (comentada no `Program.cs`).

**Classe:** `FiltraPoder` herda de `Menu`

| Método | Descrição |
|--------|-----------|
| `executar(List<class_vilao>)` | Ponto de entrada da funcionalidade |
| `FiltraPoderes(List<class_vilao>)` | Lista todos os poderes únicos, pede número e filtra vilões |

> A funcionalidade está implementada e aparentemente funcional, mas o `case 6` no menu foi comentado. Seria a opção 6 do menu principal.

---

### `Menu/LimparLista.cs`
**Arquivo stub — classe vazia, sem implementação.** Não é utilizado em nenhuma parte do projeto.

```csharp
internal class LimparLista { }
```

A funcionalidade de limpar lista está implementada em `Gera_Relatorio.LimparLista()`, não aqui. Este arquivo parece ser um resíduo de planejamento inicial.

---

## Arquivo de dados

### `lista_vilao.json` (raiz do repositório)
Catálogo com **20 vilões** pré-cadastrados. Ver detalhes em [07 — Dados](07-banco-de-dados.md).
