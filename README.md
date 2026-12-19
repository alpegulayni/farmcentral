# FarmCentral API

FarmCentral is a .NET 8 REST API for farm operations, built with Clean Architecture.

## Architecture

The API is organized into four layers. Dependencies point inward: the API and Infrastructure depend on Application abstractions, while Domain remains independent of frameworks and storage.

```mermaid
flowchart TB
    Client["Web / API clients"] --> API["FarmCentral.Api<br/>ASP.NET Core controllers"]
    API --> APP["FarmCentral.Application<br/>Use cases and abstractions"]
    INFRA["FarmCentral.Infrastructure<br/>EF Core persistence and integrations"] --> APP
    INFRA --> DOMAIN["FarmCentral.Domain<br/>Entities and business rules"]
    APP --> DOMAIN
    INFRA --> DB[("Microsoft SQL Server")]
    INFRA --> S3[("Private Amazon S3<br/>Livestock photos")]
    API --> SWAGGER["Swagger / OpenAPI"]
    API --> HEALTH["GET /health"]
```

### Project responsibilities

- **Domain** — business entities and rules; no infrastructure dependencies.
- **Application** — use-case contracts and abstractions.
- **Infrastructure** — EF Core persistence using **Microsoft SQL Server**, plus external integrations such as private S3 photo storage.
- **Api** — ASP.NET Core controllers, HTTP concerns, Swagger and health endpoint.

## Requirements

- .NET SDK 8
- Docker Desktop (for the optional local SQL Server container), or access to an existing SQL Server instance

## Database

FarmCentral uses **SQL Server**. The API configures Entity Framework Core with the SQL Server provider (`UseSqlServer`). Do not use PostgreSQL or Npgsql for this application.

### Start a local SQL Server (optional)

A local SQL Server Developer container is provided for development only:

```bash
docker compose up -d
```

The container listens on port `1433`. The compose file uses a development-only SA password; change it before using this setup outside a disposable local environment.

### Configure the connection string

The API reads the connection string from `ConnectionStrings:FarmCentral`. Use .NET User Secrets for local development:

```bash
dotnet user-secrets init --project src/FarmCentral.Api
dotnet user-secrets set "ConnectionStrings:FarmCentral" "Server=localhost,1433;Database=FarmCentral;User Id=sa;Password=YourStrong!Passw0rd;Encrypt=True;TrustServerCertificate=True" --project src/FarmCentral.Api
```

Alternatively, set the environment variable. ASP.NET Core maps double underscores to configuration separators:

```powershell
$env:ConnectionStrings__FarmCentral = "Server=localhost,1433;Database=FarmCentral;User Id=sa;Password=YourStrong!Passw0rd;Encrypt=True;TrustServerCertificate=True"
```

For a deployed environment, provide the connection string through the host secret/configuration mechanism. Do not commit real credentials to source control. Use the existing SQL Server instance and database for the deployed FarmCentral environment; this repository local Docker setup is not intended to replace or provision that production database.

## Run locally

1. Start the local SQL Server container if you need one:

   ```bash
   docker compose up -d
   ```

2. Configure `ConnectionStrings:FarmCentral` using User Secrets or the environment variable shown above.
3. Restore and run:

   ```bash
   dotnet restore
   dotnet run --project src/FarmCentral.Api
   ```

4. Open the Swagger URL printed by the application, or call `GET /health`.

## Database migrations

EF Core migrations are maintained in `src/FarmCentral.Infrastructure/Persistence/Migrations`. Apply migrations to the intended SQL Server database using the repository established deployment process. Always confirm the target connection string before applying migrations, and take an appropriate backup before changing a non-disposable database.

## API overview

The API exposes versioned endpoints under `/api/v1`. Use Swagger/OpenAPI at runtime for the complete, current endpoint contract.

### Livestock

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

### General livestock expenses

General expenses are recorded separately from individual livestock expenses and production-group expenses. The ledger is associated with a livestock type and supports manual allocations to active animals of the matching type.

- `GET /api/v1/general-livestock-expenses` — list ledger entries with allocated and remaining balances.
- `POST /api/v1/general-livestock-expenses` — create a general expense.
- `POST /api/v1/general-livestock-expenses/{id}/allocations` — allocate part of an expense to one or more eligible animals.
- `GET /api/v1/general-livestock-expenses/{id}/allocations` — view allocation history.

Allocation requests are validated against the expense's remaining balance. This ledger does not replace individual or production-group expense records.

## Livestock photos (Amazon S3)

Livestock photos are uploaded through the API and stored in a private S3 bucket. The API stores the S3 object key in the existing `Livestock.PhotoUrl` column; responses expose a same-origin `/api/v1/livestock/{id}/photo` URL. That endpoint redirects to a short-lived (15-minute) pre-signed S3 URL, so the bucket does not need public read access.

Configure the bucket and AWS region:

```powershell
$env:AWS__Region = "ap-southeast-2"
$env:AWS__S3__LivestockPhotosBucket = "your-private-bucket-name"
```

Provide AWS credentials through the standard AWS SDK credential chain, preferably an AWS profile locally and an EC2 instance role in AWS.

The EC2 instance role needs `s3:PutObject`, `s3:GetObject`, and `s3:DeleteObject` for the bucket `livestock/*` prefix. Keep S3 Block Public Access enabled. Do not commit access keys or secrets.

### Endpoints

- `POST /api/v1/livestock/{id}/photo` — multipart form upload using field name `file`; accepts JPEG, PNG, or WebP up to 5 MB.
- `GET /api/v1/livestock/{id}/photo` — redirects to a time-limited pre-signed S3 read URL.

Uploading a replacement photo deletes the previous S3 object after the database update succeeds. No database migration is needed because the existing nullable `PhotoUrl` column is reused to store the S3 object key.
