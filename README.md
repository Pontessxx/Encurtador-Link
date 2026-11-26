# Encurtador Link

API .NET 10 de encurtador de links, em camadas (WebApi, Application, Domain, Infra).

- `POST /v1/shorten`: cria um link curto.
- `GET /{shortCode}`: redireciona (302) para a URL original.

> Em desenvolvimento: falta a reserva de IDs, então encurtar uma URL válida responde 500. As duas rotas precisam do Cassandra no ar. Veja `docs/proximos.html`.

A API precisa de `Hashids:Secret`. No Docker, preencha `HASHIDS_SECRET` no `.env`; rodando local, o `appsettings.Development.json` tem um valor de desenvolvimento.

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

O `cassandra-init` sobe o Cassandra, espera ele ficar pronto, cria o usuário definido em `CASSANDRA_USER` / `CASSANDRA_PASSWORD` e roda o `db/01_tables.cql`. O superusuário padrão `cassandra`/`cassandra` continua ativo, então use essa configuração só em desenvolvimento local. A API lê a conexão da seção `Cassandra` (`ContactPoint`, `Port`, `Keyspace`, `Username` e `Password`; veja `appsettings.Development.json`); no Docker os valores são passados por variáveis `Cassandra__*`. Rodando local, a senha do `.env` precisa ser a mesma de `Cassandra:Password`.

Para subir somente o container da API (o banco precisa estar acessível):

```
docker compose up --build --no-deps api
```
