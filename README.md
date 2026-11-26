# Encurtador Link

API .NET 10 de encurtador de links, em camadas (WebApi, Application, Domain, Infra).

- `POST /v1/shorten`: cria um link curto.
- `GET /{shortCode}`: redireciona (302) para a URL original.

> Em desenvolvimento. O fluxo com o Cassandra foi testado manualmente. As duas rotas precisam do banco no ar. Veja `docs/proximos.html`.

A API precisa de `Hashids:Secret`. No Docker, preencha `HASHIDS_SECRET` no `.env`. Com `dotnet run`, o `.env` não é lido: grave a secret e a senha do banco no user-secrets, que fica fora do repositório:

```
dotnet user-secrets set "Hashids:Secret" "sua_secret" --project src/Encurtador.WebApi
dotnet user-secrets set "Cassandra:Password" "a_mesma_senha_do_env" --project src/Encurtador.WebApi
```

O user-secrets só é lido em `Development`. Não coloque senhas nem secrets nos arquivos `appsettings*.json`.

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

O `cassandra-init` sobe o Cassandra, espera ele ficar pronto, cria o usuário definido em `CASSANDRA_USER` / `CASSANDRA_PASSWORD` e roda o `db/01_tables.cql`. O superusuário padrão `cassandra`/`cassandra` continua ativo, então use essa configuração só em desenvolvimento local. A API lê a conexão da seção `Cassandra` (`ContactPoint`, `Port`, `Keyspace`, `Username` e `Password`); no Docker os valores são passados por variáveis `Cassandra__*`. Rodando local, a senha vem do user-secrets (o restante está no `appsettings.Development.json`) e precisa ser a mesma do `.env`.

Para subir somente o container da API (o banco precisa estar acessível):

```
docker compose up --build --no-deps api
```

## Testar o redirecionamento

No Swagger, o `GET /{shortCode}` pode mostrar `Failed to fetch`. O Swagger usa `fetch`, que segue o 302 até o site de destino, e o navegador bloqueia a resposta se esse site não liberar CORS. Abra o link curto na barra do navegador ou use o `curl` sem `-L` (no PowerShell, `curl.exe`), trocando a porta e o código:

```
curl -i http://localhost:5116/abc123
```

## Testes automatizados

Precisam do SDK do .NET 10. Não precisam de Docker nem do Cassandra:

```
dotnet test Encurtador.slnx
```

Há um projeto em `test/` para cada camada, com xUnit:

| Projeto | O que testa |
|---|---|
| `Encurtador.Domain.Tests` | Entidade `ShortUrl` |
| `Encurtador.Application.Tests` | `UrlShortService`, `Result` e injeção de dependência |
| `Encurtador.Infra.Tests` | Geradores de ID e código, repositórios e injeção de dependência |
| `Encurtador.WebApi.Tests` | Rotas com a API em memória e conversão de erros em status HTTP |

Nos testes, o banco é simulado. Eles não verificam se o CQL funciona em um Cassandra real.

Para gerar os relatórios de cobertura (um `coverage.cobertura.xml` por projeto, em `TestResults/`):

```
dotnet test Encurtador.slnx --collect:"XPlat Code Coverage"
```

Nos projetos de teste, os `using` também ficam no `GlobalUsings.cs`.

## Licença

[MIT](LICENSE)
