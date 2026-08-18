# 08 — Setup e Desenvolvimento

## Pré-requisitos

- .NET SDK 8 (o `TargetFramework` é `net8.0`; SDKs mais novos com runtime 8.0 instalado também
  funcionam)
- Node.js 18+ e npm

## Backend

```bash
cd backend/HealthAtlas.Api
dotnet run
```

Sobe em `http://localhost:5199`. Na primeira execução, o banco SQLite (`healthatlas.db`) é criado
e populado com as 8 doenças iniciais automaticamente (ver `Data/SeedData.cs`).

Swagger (apenas em Development): `http://localhost:5199/swagger`.

## Frontend

```bash
cd frontend-health
npm install
npm run dev
```

Sobe em `http://localhost:5174`. Em desenvolvimento, o proxy do Vite (`vite.config.ts`) já
redireciona `/api` e `/images` para `http://localhost:5199` — não é preciso configurar
`VITE_API_URL` localmente.

## Rodando os dois catálogos ao mesmo tempo

Como as portas são distintas das do Rogues Gallery (5099/5173), é possível rodar os quatro
processos (`RoguesGallery.Api`, `HealthAtlas.Api`, `frontend`, `frontend-health`)
simultaneamente sem conflito, cada um em seu terminal.

## Build de produção

```bash
# backend
cd backend/HealthAtlas.Api && dotnet build -c Release

# frontend (roda tsc + vite build)
cd frontend-health && npm run build
```

## Resetando o banco local

Apague `backend/HealthAtlas.Api/healthatlas.db*` e rode `dotnet run` novamente — o seed roda de
novo automaticamente (só popula se a tabela `Diseases` estiver vazia).

## Variáveis de ambiente do frontend

Ver `frontend-health/.env.example`. Só é necessário criar um `.env` com `VITE_API_URL` quando o
frontend e a API estiverem em hosts diferentes (produção); em desenvolvimento local, deixe sem
`.env` — o proxy do Vite cuida disso.
