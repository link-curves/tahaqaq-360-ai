# Tahaqaq 360 (تحقق)

Arabic-first fact-checking and media literacy platform.

**Stack:** .NET 10 (ASP.NET Core, EF Core, Npgsql) · Next.js 16 + TypeScript · PostgreSQL (Supabase in production) · Keycloak · .NET Aspire.

## Run it locally

Needs: .NET 10 SDK, Node 22 with pnpm, Docker.

```powershell
# from the repo root
dotnet tool restore
pnpm install
dotnet run --project src/Tahaqaq.AppHost
```

Open the Aspire dashboard link printed in the console. It starts Postgres, Keycloak (port 8080),
the API, and the website (http://localhost:3000).

- Public site: http://localhost:3000/ar (English: `/en`)
- Admin: http://localhost:3000/admin, log in as `admin`, `moderator` or `reader`.
  The password is the `dev-user-password` parameter in the dashboard.

## Tests

```powershell
dotnet test Tahaqaq.slnx --filter "FullyQualifiedName!~IntegrationTests"   # fast
dotnet test Tahaqaq.slnx --filter "FullyQualifiedName~IntegrationTests"    # needs Docker
pnpm lint; pnpm typecheck
```

See `CLAUDE.md` for the structure and the rules.
