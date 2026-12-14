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

## Livestock photos (Amazon S3)

Livestock photos are uploaded through the API and stored in a private S3 bucket. The API stores the S3 object key in the existing `Livestock.PhotoUrl` column; responses expose a same-origin `/api/v1/livestock/{id}/photo` URL. That endpoint redirects to a short-lived (15-minute) pre-signed S3 URL, so the bucket does not need public read access.

Configure the bucket and AWS region:

```bash
# PowerShell (local development)
$env:AWS__Region="ap-southeast-2"
$env:AWS__S3__LivestockPhotosBucket="your-private-bucket-name"

# Provide AWS credentials through the standard AWS SDK credential chain,
# preferably an AWS profile locally and an EC2 instance role in AWS.
```

The EC2 instance role needs `s3:PutObject`, `s3:GetObject`, and `s3:DeleteObject` for the bucket's `livestock/*` prefix. Keep S3 Block Public Access enabled. Do not commit access keys or secrets.

### Endpoints

- `POST /api/v1/livestock/{id}/photo` — multipart form upload using field name `file`; accepts JPEG, PNG, or WebP up to 5 MB.
- `GET /api/v1/livestock/{id}/photo` — redirects to a time-limited pre-signed S3 read URL.

Uploading a replacement photo deletes the previous S3 object after the database update succeeds. No database migration is needed because the existing nullable `PhotoUrl` column is reused to store the S3 object key.
