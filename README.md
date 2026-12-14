# FarmCentral API

FarmCentral is a .NET 8 REST API starter for farm operations, built with Clean Architecture.

## Architecture

- **Domain** — business entities and rules; no infrastructure dependencies.
- **Application** — use-case contracts and abstractions.
- **Infrastructure** — EF Core persistence using PostgreSQL.
- **Api** — ASP.NET Core controllers, HTTP concerns, Swagger and health endpoint.

Dependencies point inward. The Domain layer stays independent of frameworks and storage.

## Requirements

- .NET SDK 8
- Docker Desktop (for local PostgreSQL)

## Run locally

1. Start PostgreSQL:

   ```bash
   docker compose up -d
   ```

2. Set the connection string using user secrets (recommended):

   ```bash
   dotnet user-secrets init --project src/FarmCentral.Api
   dotnet user-secrets set "ConnectionStrings:FarmCentral" "Host=localhost;Port=5432;Database=farmcentral;Username=farmcentral;Password=local_dev_password" --project src/FarmCentral.Api
   ```

3. Restore and run:

   ```bash
   dotnet restore
   dotnet run --project src/FarmCentral.Api
   ```

4. Open the Swagger URL printed by the application, or call `GET /health`.

> Database migrations and authentication are intentionally not enabled yet. Add migrations once the initial data model is agreed, and configure authentication/authorization before exposing the API publicly.

## Initial API

- `GET /health`
- `GET /api/v1/livestock`
- `GET /api/v1/livestock/{id}`
- `POST /api/v1/livestock`

Example request:

```json
{
  "tagNumber": "COW-0001",
  "name": "Brahman Cross",
  "type": "Cattle",
  "birthDate": "2024-01-15"
}
```
