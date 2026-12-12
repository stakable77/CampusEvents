# Campus Events Management System (CEMS)

Course Project #1 (COMP2052) - a server-rendered ASP.NET Core MVC application with
ASP.NET Core Identity, EF Core, SQL Server, project-owned CSS, and an xUnit test project.

**Deployed application:** https://cems-esteban-123-h2f8azh0cde9ftc0.spaincentral-01.azurewebsites.net/Events

## Repository layout

- `CampusEvents.slnx` - solution file
- `src/CampusEvents/` - MVC application (controllers, services, views, EF Core migrations)
- `tests/CampusEvents.Tests/` - relational and authenticated HTTP tests (xUnit, real SQL Server)
- `.github/workflows/cems-ci.yml` - CI: restore, Release build, tests, publish, SHA-256
- `.github/workflows/cems-deploy-azure.yml` - CD: runs CI first, then deploys to Azure App Service
- `RTM.MD` - requirement traceability matrix
- `docs/` - per-lesson traceability and exercise records

## Prerequisites

- .NET 10 SDK (`dotnet --version`; target framework `net10.0`)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) for Development and the tests
- EF Core tools 10.0.13, restored from the tool manifest: `dotnet tool restore`

## Clone, build and test

```cmd
git clone https://github.com/stakable77/CampusEvents.git
cd CampusEvents
dotnet tool restore
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx -c Release --no-restore
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build
```

The tests create a disposable database per test on LocalDB and drop it afterwards.
They never use the application database.

## Development configuration

Secrets are never committed. Set them with user-secrets (run from the solution root):

```cmd
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<LocalDB connection string>" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@campus.local" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Password" "<choose a password>" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizer@campus.local" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Password" "<choose a password>" --project src\CampusEvents
```

Apply the migrations and run:

```cmd
dotnet ef database update -p src\CampusEvents -s src\CampusEvents -- --environment Development
dotnet run --project src\CampusEvents
```

In Development the app seeds sample categories/events and the two classroom accounts.

## Roles

- **Participant** - any registered user: browse Published events, register, cancel.
- **Organizer** - creates and manages own events and sees their rosters.
- **Administrator** - oversees all events, grants/removes the Organizer role, manages categories.

## Hardening in this release

Generic production error page (HTTP 500 with a reference id), rate limiting on account
POSTs (`RateLimiting:AccountPost:PermitLimit` / `WindowSeconds`), metadata-only HTTP logging,
security-event logging for role changes, and one shared Event row lock used by every Event writer.

## Deployment (Azure App Service + Azure SQL)

1. Push to `main`. `CEMS Azure Deploy` runs `CEMS CI` first; only if it passes does it deploy the same
   commit's Release ZIP to the Web App using GitHub OIDC (no stored Azure password).
2. Repository secrets created by Azure Deployment Center (`AZUREAPPSERVICE_CLIENTID_...`,
   `AZUREAPPSERVICE_TENANTID_...`, `AZUREAPPSERVICE_SUBSCRIPTIONID_...`). The Web App name is `cems-esteban-123`.
3. App Service settings (not in Git): `ASPNETCORE_ENVIRONMENT=Production` and
   `ConnectionStrings__DefaultConnection` (runtime SQL user, `Encrypt=True`).
4. Schema: generate a reviewed script with
   `dotnet ef migrations script --idempotent -p src\CampusEvents -s src\CampusEvents -o artifacts\cems-idempotent.sql`
   and apply it with the SQL administrator. The app never migrates the database itself.
5. First Administrator: temporarily set `Bootstrap:Enabled=true` plus the four `SeedAccounts__...`
   settings, start the app once, then remove all of them.

Never commit secrets, local databases, `bin/`, `obj/`, `publish/` or `artifacts/`.
