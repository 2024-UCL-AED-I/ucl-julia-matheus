# 09 — Setup e Deploy

Guia prático para rodar o projeto localmente, configurar a Marvel API e publicar.

---

## 1. Rodar localmente

### Pré-requisitos

| Ferramenta | Versão mínima | Verificar com |
|-----------|--------------|---------------|
| .NET SDK | 8.0 | `dotnet --version` |
| Node.js | 18 | `node --version` |

### Backend

```bash
cd backend/RoguesGallery.Api
dotnet run
```

Sobe em `http://localhost:5099`. Na primeira execução o banco SQLite é criado e os 20 vilões do `lista_vilao.json` são importados automaticamente.

Documentação interativa da API (apenas em Development): `http://localhost:5099/swagger`

### Frontend

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

Abre em `http://localhost:5173`. O proxy do Vite redireciona `/api` e `/images` para o backend — não é preciso configurar nada.

### Abrir no iPhone (rede local)

1. Descubra o IP da máquina:
   ```bash
   ipconfig
   ```
   Procure o `Endereço IPv4` da sua rede Wi-Fi (ex.: `192.168.0.15`).

2. Rode o Vite exposto na rede:
   ```bash
   npm run dev -- --host
   ```

3. No iPhone (mesma rede Wi-Fi), acesse `http://192.168.0.15:5173`.

4. No Safari: **Compartilhar → Adicionar à Tela de Início**. O app abre em tela cheia, sem barra do navegador.

> Se não carregar, libere a porta no Firewall do Windows ou verifique se a rede está como *Privada*.

---

## 2. Configurar a Marvel API

As imagens oficiais são opcionais — o app funciona sem elas (mostra o ícone 🕷️ como placeholder).

### Passo 1 — Criar a conta (você precisa fazer isto)

1. Acesse **https://developer.marvel.com**
2. Clique em *Get a Key* e crie sua conta (gratuita).
3. No painel, copie a **Public Key** e a **Private Key**.
4. Em *Account → Edit profile*, adicione `localhost` e o domínio do seu app à lista de **Authorized Referrers**.

> O plano gratuito permite 3.000 chamadas por dia — muito mais do que este app precisa.

### Passo 2 — Guardar as chaves localmente

Use **User Secrets** para que as chaves nunca entrem no Git:

```bash
cd backend/RoguesGallery.Api
dotnet user-secrets init
dotnet user-secrets set "Marvel:PublicKey" "SUA_PUBLIC_KEY"
dotnet user-secrets set "Marvel:PrivateKey" "SUA_PRIVATE_KEY"
```

As chaves ficam fora do repositório, em `%APPDATA%\Microsoft\UserSecrets\`.

> ⚠️ **Nunca** coloque as chaves no `appsettings.json` — esse arquivo é versionado.

### Passo 3 — Usar no app

Na tela de detalhe de um vilão, toque em **🦸 Buscar na Marvel API**.

A Marvel indexa os personagens em inglês. Para os vilões que não forem encontrados, edite o vilão e preencha o campo **Nome em inglês**:

| Nome no app | Nome em inglês |
|------------|---------------|
| Duende Verde | Green Goblin |
| Doutor Octopus | Doctor Octopus |
| Lagarto | Lizard |
| Abutre | Vulture |
| Homem Areia | Sandman |
| Mystério | Mysterio |
| Rino | Rhino |
| Chacal | Jackal |
| Escorpião | Scorpion |
| Camaleão | Chameleon |
| Rei do Crime | Kingpin |
| Gata Negra | Black Cat |
| Kraven, o Caçador | Kraven the Hunter |
| Duende Macabro | Hobgoblin |
| Carnificina | Carnage |

*(Venom, Electro, Shocker e Morbius já têm o mesmo nome em inglês. "Data Mestre" é um personagem original — use upload manual.)*

---

## 3. Deploy

A arquitetura publicada fica assim:

```
   iPhone
      │  https
      ▼
  ┌──────────────┐   /api/*   ┌──────────────────┐
  │   Vercel     │ ─────────► │   Render         │
  │  (frontend)  │            │  (API + SQLite)  │
  └──────────────┘            └──────────────────┘
                                      │
                                 disco 1 GB
                              (banco + imagens)
```

### 3.1 Backend no Render

1. Acesse **https://render.com** e conecte sua conta do GitHub.
2. *New → Blueprint* e aponte para este repositório. O arquivo [`render.yaml`](../render.yaml) já define tudo:
   - build via `backend/Dockerfile`
   - disco persistente de 1 GB montado em `/app/data`
   - health check em `/api/vilao`
3. Antes de confirmar, preencha as variáveis marcadas como `sync: false`:

   | Variável | Valor |
   |----------|-------|
   | `Marvel__PublicKey` | sua public key |
   | `Marvel__PrivateKey` | sua private key |
   | `Cors__AllowedOrigins__0` | URL do frontend (preencha após o passo 3.2) |

4. Anote a URL gerada, algo como `https://rogues-gallery-api.onrender.com`.

> **Nota do plano gratuito:** o serviço hiberna após ~15 min sem uso. A primeira requisição depois disso leva de 30 s a 1 min para responder. É o comportamento esperado.

> O **duplo underline** (`__`) nas variáveis é como o ASP.NET Core representa o `:` da configuração em variáveis de ambiente.

### 3.2 Frontend na Vercel

1. Acesse **https://vercel.com** e importe o repositório.
2. Configure o projeto:

   | Campo | Valor |
   |-------|-------|
   | Root Directory | `frontend` |
   | Framework Preset | Vite *(detectado automaticamente)* |

3. Em *Environment Variables*, adicione:

   | Variável | Valor |
   |----------|-------|
   | `VITE_API_URL` | `https://rogues-gallery-api.onrender.com` *(sem barra no final)* |

4. Faça o deploy e copie a URL gerada.

### 3.3 Fechar o ciclo do CORS

Volte ao Render e defina `Cors__AllowedOrigins__0` com a URL da Vercel (ex.: `https://rogues-gallery.vercel.app`, **sem** barra no final). O serviço reinicia sozinho.

Sem esse passo o navegador bloqueia as chamadas à API.

---

## 4. Limitações conhecidas em produção

| Limitação | Detalhe | Como resolver |
|-----------|---------|--------------|
| Cold start | O plano gratuito do Render hiberna após 15 min | Plano pago, ou aceitar a espera |
| Imagens no disco | Uploads vão para o disco do container | O `render.yaml` já monta um volume persistente. Para escalar, migrar para Cloudinary ou S3 |
| Sem autenticação | Qualquer pessoa com a URL pode editar | Adicionar login se o app deixar de ser pessoal |
| SQLite | Um arquivo único, sem concorrência de escrita | Suficiente para uso pessoal; migrar para PostgreSQL se crescer |

---

## 5. Comandos úteis

```bash
dotnet build backend/RoguesGallery.Api/RoguesGallery.Api.csproj
```

```bash
cd frontend && npm run build
```

Recriar o banco do zero (apaga todos os dados e reimporta o JSON):

```bash
rm backend/RoguesGallery.Api/roguesgallery.db*
```

Testar a imagem Docker localmente (o contexto deve ser a raiz do repositório):

```bash
docker build -f backend/Dockerfile -t rogues-api .
```
