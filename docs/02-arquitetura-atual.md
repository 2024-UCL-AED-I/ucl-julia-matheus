# 02 — Arquitetura Atual

## Tipo de aplicação

Aplicação de **console (.exe)** para Windows, desenvolvida em C# com .NET 8. Sem camadas web, sem banco de dados relacional, sem serviços externos.

---

## Organização em camadas (informal)

O projeto não usa uma arquitetura formalmente definida, mas é possível identificar três camadas implícitas:

```
┌──────────────────────────────────────────────┐
│               Program.cs (Ponto de Entrada)  │
│       Loop principal do menu (switch/case)   │
└────────────────────┬─────────────────────────┘
                     │ instancia e chama
          ┌──────────┴──────────────────────┐
          │       Camada de Menu            │
          │  (pasta Menu/)                  │
          │  PesquisaVilao                  │
          │  Exibir_lista_de_viloes_favori… │
          │  Excluir_vilao_da_lista         │
          │  Gera_Relatorio                 │
          │  FiltraPoder (desativado)       │
          │  LimparLista (stub vazio)       │
          └──────────┬──────────────────────┘
                     │ herda de e usa
          ┌──────────┴──────────────────────┐
          │       Camada Base / Utilitários │
          │  Menu (classe base)             │
          │  TEXTOS (textos ASCII / UI)     │
          └──────────┬──────────────────────┘
                     │ manipula
          ┌──────────┴──────────────────────┐
          │       Camada de Modelo          │
          │  class_vilao                    │
          │  SuperPoder                     │
          │  class_vilao.Extras (nested)    │
          └──────────┬──────────────────────┘
                     │ carregado por
          ┌──────────┴──────────────────────┐
          │       Controlador de Dados      │
          │  PreencheListaVilao             │
          │  (leitura JSON + leitura TXT)   │
          └─────────────────────────────────┘
```

---

## Namespaces utilizados

| Namespace | Localização | Descrição |
|-----------|-------------|-----------|
| `Spider_Man_s_Rogues_Gallery.Classes` | `Classes/` | Modelos de dados (`class_vilao`, `SuperPoder`) |
| `Spider_Man_s_Rogues_Gallery.Controladores` | `Controladores/` | Leitura de arquivos e montagem das listas |
| `Spider_Man_s_Rogues_Gallery.Apresentação` | `Controladores/TEXTOS.cs` | Textos, ASCII art, mensagens de UI |
| `Spider_Man_s_Rogues_Gallery.Menu` | `Menu/` | Lógica de cada opção do menu |
| *(raiz)* | `Program.cs` | Ponto de entrada e loop principal |

> **Atenção:** A classe `TEXTOS` está fisicamente na pasta `Controladores/`, mas seu namespace é `Apresentação` — há uma inconsistência entre a localização no sistema de arquivos e o namespace declarado.

---

## Herança de classes

```
TEXTOS (Apresentação)
  └── Menu (Menu)           ← herda de TEXTOS
        ├── PesquisaVilao
        ├── Exibir_lista_de_viloes_favoritos
        ├── Excluir_vilao_da_lista
        ├── Gera_Relatorio
        └── FiltraPoder
```

A classe `Menu` funciona como a **classe base** de todas as telas de funcionalidade, fornecendo métodos reutilizáveis de UI (`Exibir_titulo_funcao`, `Exibi_lista`, `finaliza_funcao`).

---

## Fluxo de dados

```
lista_vilao.json  ─────────────────► PreencheListaVilao.Viloes_em_json()
                                              │
                                              ▼
                                    List<class_vilao> list_viloes
                                              │
                               ┌─────────────┴─────────────┐
                               │                           │
                               ▼                           ▼
            PreencheListaVilao              (relatório .txt no Desktop)
            .list_vilao_favoritados()  ◄─── leitura ao iniciar
                               │
                               ▼
                    List<class_vilao> list_vilao_favoritados
                               │
                    ┌──────────┴──────────────┐
                    │ em memória              │ em disco (gerado pelo programa)
                    ▼                         ▼
             Operações do menu       "Relatório Spider-Man's Rogues Gallery.txt"
                                      (no Desktop do Windows)
```

---

## Persistência

O sistema usa **dois arquivos** no disco:

| Arquivo | Formato | Localização | Propósito |
|---------|---------|-------------|-----------|
| `lista_vilao.json` | JSON | Raiz do repositório | Catálogo fixo de vilões (somente leitura) |
| `Relatório Spider-Man's Rogues Gallery.txt` | Texto livre | Desktop do Windows | Relatório de favoritos (leitura + escrita) |

Não há banco de dados, ORM ou qualquer forma de persistência estruturada além desses dois arquivos.
