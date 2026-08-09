# 05 — Fluxos do Sistema

## Fluxo 1: Inicialização do programa

```
Execução do .exe
       │
       ▼
PreencheListaVilao (construtor estático)
  └─ File.ReadAllText("..\..\..\..\lista_vilao.json")
       │
       ▼ (se o arquivo não existir, exceção não tratada encerra o programa)
       │
Program.Main()
  ├─ vilao.Viloes_em_json()
  │    └─ JsonSerializer.Deserialize<List<class_vilao>>(jsonString)
  │         └─ Para cada vilão: construtor chama SuperPoder.CriarListaDeSuperPoderes()
  │
  ├─ vilao.list_vilao_favoritados(list_viloes)
  │    ├─ Tenta ler "%USERPROFILE%\Desktop\Relatório Spider-Man's Rogues Gallery.txt"
  │    ├─ Se não existir ou houver erro: imprime mensagem de erro, retorna lista vazia
  │    └─ Extrai nomes após "Nome do Vilão:" e cruza com list_viloes
  │
  ├─ TEXTOS.Texto_Slogan()  ← exibe ASCII art
  │
  └─ MenuPrincipal()  ← inicia o loop
```

---

## Fluxo 2: Loop principal do menu

```
MenuPrincipal()
  └─ loop do { ... } while (continuar)
         │
         ├─ TEXTOS.TextoDoMenuPrincipal()  ← imprime menu
         ├─ Console.ReadLine() → int.Parse()
         │
         switch (n):
         │
         ├─ 1 → PesquisaVilao.Executar()
         ├─ 2 → Exibir_lista_de_viloes_favoritos.Executar()
         ├─ 3 → Excluir_vilao_da_lista.Executar()
         ├─ 4 → Gera_Relatorio.Executar()
         ├─ 5 → Gera_Relatorio.LimparLista()
         ├─ 0 → Texto_Encerra_Programa() + continuar = false + return
         ├─ -100 → Texto_slogan_EasterEgg() + Texto_EasterEgg() + return
         └─ default → Texto_opcaoInvalida() + MenuPrincipal() (RECURSÃO!)
```

> ⚠️ **Problema:** O `default` chama `MenuPrincipal()` recursivamente. A cada opção inválida, um novo frame é empilhado. Com muitas entradas inválidas, isso pode causar `StackOverflowException`. O correto seria simplesmente deixar o loop `do/while` iterar naturalmente.

---

## Fluxo 3: Pesquisar vilão (opção 1)

```
PesquisaVilao.Executar()
       │
       ├─ Console.Clear()
       ├─ Exibir_titulo_funcao("Pesquisando vilão...")
       ├─ Exibi_lista(list_viloes)  ← lista todos os vilões numerados
       ├─ Console.ReadLine() → nome_do_vilao
       │
       ├─ list_viloes.Find(v => v.nome_do_vilao.Equals(nome, OrdinalIgnoreCase))
       │    ├─ SE encontrado: vilaoEncontrado.Exibir_detalhes_do_vilao()
       │    └─ SE não encontrado: vilaoEncontrado = null
       │
       ├─ int.Parse(nome_do_vilao)  ← ⚠️ pode lançar FormatException se entrada for texto
       │    ├─ SE número <= Count: exibe detalhes por índice, atualiza vilaoEncontrado
       │    └─ ELSE: "Vilão não encontrado."
       │
       ├─ "Deseja favoritar este vilão? (s/n)"
       │    └─ SE "s" ou "S":
       │         ├─ SE não está em list_vilao_favoritados: adiciona + mensagem sucesso
       │         └─ SE já está: "Vilão já presente na sua lista!!"
       │
       └─ finaliza_funcao()  ← "Digite qualquer tecla para voltar ao menu"
```

---

## Fluxo 4: Gerar relatório (opção 4)

```
Gera_Relatorio.Executar()
       │
       ├─ Console.Clear()
       ├─ Limpar_Relatorio()  ← File.WriteAllText(filePath, string.Empty)
       ├─ Exibir_titulo_funcao("Gerando Relatório...")
       │
       ├─ SE list_VilaoFavoritos.Count > 0:
       │    ├─ File.AppendAllText: cabeçalho com total de favoritos
       │    └─ Para cada vilão:
       │         ├─ File.AppendAllText: número do vilão
       │         ├─ File.AppendAllText: vilao.ConteudoRelatorio
       │         └─ File.AppendAllText: linha separadora
       │    └─ "Relatório criado com sucesso na área de trabalho!"
       │
       └─ SE lista vazia: Texto_ListaVazia()
          finaliza_funcao()
```

---

## Fluxo 5: Limpar lista (opção 5)

```
Gera_Relatorio.LimparLista()
       │
       ├─ Exibir_titulo_funcao("Limpando Lista...")
       │
       ├─ SE listaViloes.Count > 0 OU arquivo NÃO existe:   ← ⚠️ condição provavelmente invertida
       │    ├─ "Você tem certeza...? Digite (\"Sim\")"
       │    ├─ Console.ReadLine() → escolha
       │    │
       │    ├─ SE escolha == "S", "s" ou "1":
       │    │    ├─ listaViloes.Clear()
       │    │    └─ Limpar_Relatorio()
       │    │
       │    └─ ELSE: "Lista Preservada!!"
       │
       └─ ELSE (lista vazia E arquivo existe): Texto_ListaVazia()
          finaliza_funcao()
```

---

## Fluxo 6: Carregamento de favoritos ao iniciar

Este fluxo é importante para entender como a persistência funciona:

```
Ao iniciar o programa:
       │
       ├─ Lê "%USERPROFILE%\Desktop\Relatório Spider-Man's Rogues Gallery.txt"
       │
       ├─ Para cada linha do arquivo:
       │    └─ SE linha começa com "Nome do Vilão:":
       │         └─ Extrai o nome após ":" (remove espaços e ponto final)
       │              └─ Adiciona ao set de nomes (sem duplicatas)
       │
       └─ Para cada nome encontrado:
            └─ Busca em list_viloes pelo nome exato
                 └─ SE encontrado: adiciona à list_vilao_favoritados
```

**Implicação:** A lista de favoritos **só é restaurada corretamente se o relatório `.txt` no Desktop existir e estiver no formato esperado**. Se o arquivo foi editado manualmente ou deletado, os favoritos são perdidos.
