# ─────────────────────────────────────────────────────────────────
# Build
# Contexto de build esperado: a RAIZ do repositório
#   docker build -f backend/Dockerfile -t rogues-api .
# ─────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore em camada separada — aproveita cache quando só o código muda
COPY backend/RoguesGallery.Api/RoguesGallery.Api.csproj ./RoguesGallery.Api/
RUN dotnet restore ./RoguesGallery.Api/RoguesGallery.Api.csproj

COPY backend/RoguesGallery.Api/ ./RoguesGallery.Api/
RUN dotnet publish ./RoguesGallery.Api/RoguesGallery.Api.csproj \
    -c Release -o /app/publish --no-restore

# ─────────────────────────────────────────────────────────────────
# Runtime
# ─────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish ./

# Dados de seed: copiados da raiz do repositório para junto do app
COPY lista_vilao.json ./lista_vilao.json

# Diretório de uploads e do banco.
# ATENÇÃO: em hospedagens sem volume persistente, o conteúdo é perdido
# a cada redeploy. Monte um volume em /app/data para persistir.
RUN mkdir -p /app/wwwroot/images/viloes /app/data

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/roguesgallery.db"

# A maioria das PaaS injeta a porta via $PORT
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "RoguesGallery.Api.dll"]
