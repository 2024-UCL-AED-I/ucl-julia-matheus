# 01 — Visão Geral

## O que é o projeto?

**Spider-Man's Rogues Gallery** é uma aplicação de console interativa escrita em C# (.NET 8). Ela permite ao usuário explorar uma coleção de vilões do universo do Homem-Aranha, pesquisar seus detalhes, montar uma lista de favoritos e exportar um relatório em texto.

O projeto foi criado como exercício acadêmico na UCL pelos estudantes **Julia Clabunde** e **Matheus Emanoel**, sob orientação do professor **André Ribeiro** (que, curiosamente, aparece na própria base de dados como o vilão fictício "Data Mestre").

---

## O que o sistema faz?

Ao iniciar, o programa:

1. Carrega a lista completa de vilões a partir de um arquivo JSON (`lista_vilao.json`) localizado na raiz do repositório.
2. Tenta carregar a lista de vilões já favoritados pelo usuário, lendo um arquivo de relatório `.txt` salvo na Área de Trabalho do Windows.
3. Exibe um menu principal com ASCII art temática do Homem-Aranha.

A partir do menu, o usuário pode:

- **Pesquisar um vilão** — buscar por nome ou número na lista e ver seus detalhes completos.
- **Favoritar um vilão** — adicioná-lo à lista de favoritos da sessão corrente.
- **Exibir lista de favoritos** — ver todos os vilões favoritados na sessão.
- **Excluir um vilão da lista** — removê-lo dos favoritos.
- **Gerar relatório** — salvar o relatório dos vilões favoritados em um arquivo `.txt` na Área de Trabalho.
- **Limpar lista** — apagar todos os favoritos da memória e o arquivo de relatório.
- **Encerrar** — sair do programa.
- **Easter egg** — digitando `-100` no menu, o programa exibe uma mensagem especial dos desenvolvedores.

---

## Escopo e limitações conhecidas

- O programa roda **exclusivamente no terminal/console** do Windows (sem interface gráfica).
- Toda a persistência é feita em **arquivos de texto** no sistema operacional (sem banco de dados).
- Os dados dos vilões são **somente leitura** — não há como adicionar, editar ou remover vilões do catálogo principal pelo programa.
- O relatório é salvo **fixamente na Área de Trabalho do Windows**, sem opção de escolha de local.
- A lista de favoritos **não persiste entre sessões** na memória interna; a "recuperação" de favoritos depende do arquivo `.txt` de relatório existente no Desktop.
