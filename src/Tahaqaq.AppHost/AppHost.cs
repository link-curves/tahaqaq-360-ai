// Starts the whole platform locally with one command: `dotnet run --project src/Tahaqaq.AppHost`.
// Open the Aspire dashboard link it prints to see every part, its logs and the generated passwords.

var builder = DistributedApplication.CreateBuilder(args);

// 1. Generated secrets. Made once, then kept in this machine's user secrets (never in git).
var webClientSecret = builder.AddParameter("keycloak-web-client-secret",
    new GenerateParameterDefault { MinLength = 32, Special = false }, secret: true, persist: true);
var devUserPassword = builder.AddParameter("dev-user-password",
    new GenerateParameterDefault { MinLength = 16, Special = false }, secret: true, persist: true);
var authSecret = builder.AddParameter("auth-secret",
    new GenerateParameterDefault { MinLength = 32, Special = false }, secret: true, persist: true);

// 2. Local Postgres, standing in for Supabase. Data survives restarts.
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);
var database = postgres.AddDatabase("tahaqaq");

// 3. Keycloak on a fixed port, so login links stay the same. The "tahaqaq" realm
//    (roles, clients, dev users) is imported from ./Realms on first start.
var keycloak = builder.AddKeycloak("keycloak", port: 8080)
    .WithDataVolume()
    .WithRealmImport("./Realms")
    .WithEnvironment("TAHAQAQ_WEB_CLIENT_SECRET", webClientSecret)
    .WithEnvironment("TAHAQAQ_DEV_USER_PASSWORD", devUserPassword)
    .WithLifetime(ContainerLifetime.Persistent);

// 4. The .NET API: waits for the database and Keycloak, applies migrations on start (Development).
var api = builder.AddDotnetProject("api", "../Tahaqaq.Api/Tahaqaq.Api.csproj")
    .WithReference(database).WaitFor(database)
    .WithReference(keycloak).WaitFor(keycloak);

// 5. The Next.js app on port 3000 (the address Keycloak allows to log in from).
builder.AddNextJsApp("web", "../../apps/web")
    .WithPnpm()
    .WithEndpoint("http", endpoint => endpoint.Port = 3000)
    .WithReference(api).WaitFor(api)
    .WithReference(keycloak)
    .WithEnvironment("API_BASE_URL", api.GetEndpoint("http"))
    .WithEnvironment("AUTH_KEYCLOAK_ISSUER", ReferenceExpression.Create($"{keycloak.GetEndpoint("http")}/realms/tahaqaq"))
    .WithEnvironment("AUTH_KEYCLOAK_ID", "tahaqaq-web")
    .WithEnvironment("AUTH_KEYCLOAK_SECRET", webClientSecret)
    .WithEnvironment("AUTH_SECRET", authSecret)
    .WithEnvironment("AUTH_URL", "http://localhost:3000")
    .WithEnvironment("AUTH_TRUST_HOST", "true");

builder.Build().Run();
