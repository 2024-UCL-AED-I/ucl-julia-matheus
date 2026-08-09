# 04 — Funcionalidades

## Resumo das opções do menu

| Tecla | Funcionalidade | Classe responsável | Status |
|-------|---------------|-------------------|--------|
| `1` | Pesquisar um vilão | `PesquisaVilao` | ✅ Ativa |
| `2` | Exibir lista de favoritos | `Exibir_lista_de_viloes_favoritos` | ✅ Ativa |
| `3` | Excluir um vilão da lista | `Excluir_vilao_da_lista` | ✅ Ativa (com bugs) |
| `4` | Gerar relatório | `Gera_Relatorio.Executar()` | ✅ Ativa |
| `5` | Limpar lista de favoritos | `Gera_Relatorio.LimparLista()` | ✅ Ativa |
| `0` | Sair | Inline em `Program.cs` | ✅ Ativa |
| `-100` | Easter egg | `TEXTOS` | ✅ Ativa |
| `6` | Filtrar por superpoder | `FiltraPoder` | ❌ Desativada (comentada) |

---

## Detalhamento de cada funcionalidade

### 1. Pesquisar um vilão (`PesquisaVilao`)

- Exibe a lista numerada de todos os vilões do catálogo.
- Aceita como entrada o **nome** do vilão (busca case-insensitive) ou o **número** da posição na lista.
- Exibe todos os campos do vilão encontrado: nome do vilão, nome civil, idade, ocupação, formação, relações, curiosidades e poderes.
- Pergunta se o usuário deseja **favoritar** o vilão encontrado.
- Se já estiver na lista de favoritos, informa que o vilão já foi adicionado.

**Limitações conhecidas:**
- A busca por nome e por número é feita sequencialmente sem `else`, podendo causar erros se a entrada for texto puro (tentativa de `int.Parse` falha).
- Se o vilão for encontrado por nome mas a entrada não for um número válido, uma `FormatException` não tratada é lançada.

---

### 2. Exibir lista de vilões favoritos (`Exibir_lista_de_viloes_favoritos`)

- Exibe a lista numerada de vilões atualmente na lista de favoritos **em memória**.
- Caso a lista esteja vazia, exibe a mensagem: *"Oops! Sua lista está vazia. Que tal adicionar alguns vilões?"*

---

### 3. Excluir um vilão da lista (`Excluir_vilao_da_lista`)

- Exibe a lista de favoritos.
- Aceita nome ou número como entrada.
- Remove o vilão encontrado da lista de favoritos em memória.
- Informa se o vilão não foi encontrado.

**Limitações conhecidas:**
- Mesma dupla busca (nome + número) sem `else`, com risco de exceção.
- A lógica de remoção por número usa o tamanho da lista após uma eventual remoção por nome, podendo gerar `IndexOutOfRangeException`.
- **Não atualiza o arquivo de relatório** — o `.txt` no Desktop permanece com o vilão que foi removido da memória.

---

### 4. Gerar relatório (`Gera_Relatorio.Executar`)

- Limpa o conteúdo do arquivo de relatório existente no Desktop.
- Grava um novo relatório com todos os vilões da lista de favoritos atual.
- Formato do relatório: número, nome do vilão, nome civil, idade, ocupação, formação, relações, curiosidades e poderes, separados por linhas tracejadas.
- Confirma no console que o relatório foi criado com sucesso.

**Localização do arquivo:** `%USERPROFILE%\Desktop\Relatório Spider-Man's Rogues Gallery.txt`

---

### 5. Limpar lista de vilões favoritos (`Gera_Relatorio.LimparLista`)

- Exibe mensagem de confirmação pedindo que o usuário digite `"Sim"`, `"s"`, `"S"` ou `"1"`.
- Se confirmado: limpa a lista de favoritos em memória **e** apaga o conteúdo do arquivo `.txt` no Desktop.
- Se não confirmado: exibe "Lista Preservada!!" e retorna ao menu.

**Observação:** A condição de exibição da tela tem um bug lógico (ver [08 — Pontos de Melhoria](08-pontos-de-melhoria.md)).

---

### 0. Sair

- Exibe mensagem de encerramento.
- Define `continuar = false` e retorna, encerrando o loop do menu.

---

### -100. Easter egg

- Exibe ASCII art adicional de dois rins (coração) e a mensagem dos desenvolvedores:
  > *"PROGRAMA DESENVOLVIDO COM MUITA LUTA! [...] Um dia você é o escolhido, no outro, o excluído!"*
- Encerra o programa após exibir a mensagem.

---

### 6. Filtrar por superpoder (desativada)

Implementada na classe `FiltraPoder`, mas **comentada** no `Program.cs` (seria o `case 6`).

Funcionamento esperado:
- Coleta todos os superpoderes únicos de todos os vilões.
- Exibe a lista numerada de poderes.
- O usuário escolhe um número.
- Exibe os vilões que possuem aquele poder.

**Nota:** Há um bug no índice de acesso à lista — `ListaPoderesString[PoderEscolhido]` deveria ser `ListaPoderesString[PoderEscolhido - 1]` para corresponder à numeração exibida ao usuário.
