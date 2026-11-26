# Encurtador Link

API .NET 10 em camadas (Api, Application, Domain, Infra), sem regras de negócio ainda.

## Configuração

```
cp .env.example .env
```

## Subir tudo (API + Cassandra) no Docker

```
docker compose up --build
```

## Subir somente a aplicação (rodando local, banco no Docker)

Sobe apenas o banco no Docker e roda a API pelo `dotnet`:

```
docker compose up -d cassandra-init
dotnet run --project src/Encurtador.WebApi
```

O `cassandra-init` sobe o Cassandra, espera ele ficar pronto, cria o usuário definido em `CASSANDRA_USER` / `CASSANDRA_PASSWORD` e roda o `db/01_tables.cql`. O superusuário padrão `cassandra`/`cassandra` continua ativo, então use essa configuração só em desenvolvimento local. A API lê a connection string de `ConnectionStrings:Default` (veja `appsettings.Development.json`); no Docker ela é passada por `ConnectionStrings__Default`.

Para subir somente o container da API (o banco precisa estar acessível):

```
docker compose up --build --no-deps api
```
