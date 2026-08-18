# 🕷️ Spider-Man's Rogues Gallery

> *Amigões da Vizinhança*

Galeria de vilões do Homem-Aranha — começou como trabalho de faculdade em C# e virou um web app.

Feito por **Julia Clabunde** e **Matheus Emanoel** na UCL.

---

## O que é

Um catálogo dos vilões do Homem-Aranha onde dá para pesquisar, filtrar por superpoder, favoritar e cadastrar novos personagens — com imagens oficiais da Marvel ou enviadas por você.

Roda no navegador e pode ser instalado na tela de início do iPhone.

---

## Estrutura

```
├── backend/                        API REST em ASP.NET Core 8 + SQLite
├── frontend/                       App React + TypeScript + Tailwind
├── docs/                           Documentação do projeto
├── lista_vilao.json                Catálogo original (popula o banco)
└── Spider-Man's Rogues Gallery/    App de console original (preservado)
```

O aplicativo de console que deu origem ao projeto continua no repositório, intacto. Ele está documentado em [docs/01](docs/01-visao-geral.md) a [docs/08](docs/08-pontos-de-melhoria.md).

---

## 🧬 Iniciativa experimental: Health Atlas

Na branch `feature/health-disease-catalog` existe uma evolução experimental
do conceito de catálogo do Rogues Gallery transportada para a área da saúde: um **atlas
interativo de doenças** para estudantes de Biomedicina, Medicina, Enfermagem, Farmácia e áreas
relacionadas — mesma ideia de ficha pesquisável, filtrável e favoritável, aplicada a doenças em
vez de vilões, com conteúdo educacional e fontes reconhecidas (OMS, CDC, Ministério da Saúde).

É um protótipo paralelo, em projetos próprios (`backend/HealthAtlas.Api`, `frontend-health/`) que
não alteram o Rogues Gallery. Ainda não foi mesclado à `main` e pode, no futuro, migrar para um
repositório independente. Documentação completa em **[docs/health/](docs/health/README.md)**.

---

## Rodando

**Backend** (`http://localhost:5099`):

```bash
cd backend/RoguesGallery.Api && dotnet run
```

**Frontend** (`http://localhost:5173`):

```bash
cd frontend && npm install && npm run dev
```

O banco é criado e populado sozinho na primeira execução.

📖 Guia completo — incluindo Marvel API, uso no iPhone e deploy — em **[docs/09-setup-e-deploy.md](docs/09-setup-e-deploy.md)**.

---

## Stack

| Camada | Tecnologias |
|--------|------------|
| Backend | ASP.NET Core 8, EF Core, SQLite |
| Frontend | React 18, TypeScript, Tailwind CSS, Vite |
| Imagens | Marvel Developer API + upload local |
| Deploy | Render (API) + Vercel (frontend) |

---

## Documentação

| Doc | Assunto |
|-----|---------|
| [01](docs/01-visao-geral.md) · [02](docs/02-arquitetura-atual.md) · [03](docs/03-estrutura-do-projeto.md) | Visão geral, arquitetura e estrutura do console original |
| [04](docs/04-funcionalidades.md) · [05](docs/05-fluxos-do-sistema.md) | Funcionalidades e fluxos |
| [06](docs/06-tecnologias-e-dependencias.md) · [07](docs/07-banco-de-dados.md) | Tecnologias e dados |
| [08](docs/08-pontos-de-melhoria.md) | Análise técnica e pontos de melhoria |
| [09](docs/09-setup-e-deploy.md) | Setup, Marvel API e deploy |

---

## Licença

[MIT](LICENSE)
