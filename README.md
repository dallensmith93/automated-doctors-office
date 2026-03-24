# Automated Doctor's Office

Production-style autonomous clinic platform built with Angular, ASP.NET Core, PostgreSQL, and strict phased delivery.

## Local Development

1. Install dependencies with `npm install`.
2. Build the backend with `dotnet build MedicalOffice.sln`.
3. Build the frontend with `npm run build`.
4. Start the local stack with `docker compose up -d`.

## Environment Variables

Copy values from `.env.example` and override as needed:

- `ASPNETCORE_ENVIRONMENT`
- `ASPNETCORE_URLS`
- `ConnectionStrings__Postgres`
- `Seed__Enabled`
- `Seed__Mode`
- `API_BASE_URL`
- `POSTGRES_DB`
- `POSTGRES_USER`
- `POSTGRES_PASSWORD`

## Verification

Run these commands for the Phase 1 baseline:

- `dotnet build MedicalOffice.sln`
- `dotnet test`
- `npm run build`
- `npm run test -- --watch=false`
- `docker compose up -d`
- `docker compose config`

## Phase 1 Scope

Phase 1 establishes:

- .NET solution and modular-monolith backend projects
- Angular workspace and standalone app shell
- PostgreSQL and Docker Compose runtime contracts
- Deterministic synthetic seed seam
- Health endpoints, logging baseline, test projects, and CI scaffold

Out of scope for Phase 1:

- Doctor generation
- Patient generation
- Matching and scheduling workflows
- RBAC implementation
- AI provider integration
