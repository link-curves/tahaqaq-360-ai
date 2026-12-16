using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Tahaqaq.Api.Endpoints;
using Tahaqaq.Api.Middleware;
using Tahaqaq.Core.Reference.Services;
using Tahaqaq.Core.Shared.Constants;
using Tahaqaq.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Aspire basics: health checks, logs, traces, service discovery.
builder.AddServiceDefaults();

// 2. Database: the "tahaqaq" connection is given by Aspire locally and by settings in production.
builder.AddNpgsqlDbContext<TahaqaqDbContext>("tahaqaq");

// 3. Login: trust tickets signed by our Keycloak realm, keep claim names as Keycloak writes them,
//    and read roles from the flat "roles" claim our realm adds.
builder.Services.AddAuthentication()
    .AddKeycloakJwtBearer("keycloak", realm: "tahaqaq", options =>
    {
        options.Audience = "tahaqaq-api";
        options.MapInboundClaims = false;
        options.TokenValidationParameters.RoleClaimType = "roles";
        options.TokenValidationParameters.NameClaimType = "preferred_username";
        // HTTPS is required everywhere except where settings turn it off (local Keycloak runs on plain http).
        options.RequireHttpsMetadata = builder.Configuration.GetValue("Keycloak:RequireHttpsMetadata", true);
    });

// 4. Deny by default: every endpoint needs a valid ticket unless it says AllowAnonymous.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(AccessPolicies.Staff, policy => policy.RequireRole(Roles.Moderator, Roles.Admin, Roles.SuperAdmin))
    .AddPolicy(AccessPolicies.Admins, policy => policy.RequireRole(Roles.Admin, Roles.SuperAdmin));

// 5. Errors: our own exceptions become clean "problem details" answers.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TahaqaqExceptionHandler>();

// 6. OpenAPI description, also written to packages/api-client on build for the TypeScript client.
builder.Services.AddOpenApi();

// 7. Managers (one per flow).
builder.Services.AddScoped<VerdictListManager>();

var app = builder.Build();

// 8. Locally and in tests, bring the database up to the latest migration on start.
//    In production, CI applies migrations instead.
if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<TahaqaqDbContext>().Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.MapDefaultEndpoints();

// 9. All routes live under /api/v1.
var api = app.MapGroup("/api/v1");
api.MapReferenceEndpoints();
api.MapAccountEndpoints();

await app.RunAsync();

/// <summary>Makes the app visible to the integration tests (WebApplicationFactory).</summary>
public partial class Program;
