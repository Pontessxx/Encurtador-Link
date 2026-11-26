# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Encurtador.slnx .
COPY src/Encurtador.WebApi/Encurtador.WebApi.csproj src/Encurtador.WebApi/
COPY src/Encurtador.Application/Encurtador.Application.csproj src/Encurtador.Application/
COPY src/Encurtador.Domain/Encurtador.Domain.csproj src/Encurtador.Domain/
COPY src/Encurtador.Infra/Encurtador.Infra.csproj src/Encurtador.Infra/
RUN dotnet restore src/Encurtador.WebApi/Encurtador.WebApi.csproj

COPY src/ src/
RUN dotnet publish src/Encurtador.WebApi/Encurtador.WebApi.csproj -c Release -o /app --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# O ambiente (Development/Production) NÃO é definido na imagem: vem de quem executa
# (docker-compose / .env / servidor). Sem a variável, o ASP.NET assume Production.
ENV ASPNETCORE_HTTP_PORTS=8080

# Versão exibida no Swagger. O workflow de release informa o número da branch.
ARG DOCKER_IMAGE_VERSION=dev
ENV DOCKER_IMAGE_VERSION=$DOCKER_IMAGE_VERSION

COPY --from=build /app .

EXPOSE 8080

ENTRYPOINT ["dotnet", "Encurtador.WebApi.dll"]
