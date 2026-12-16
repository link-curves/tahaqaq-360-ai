using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Tahaqaq.Core.Reference.Models;
using Testcontainers.PostgreSql;

namespace Tahaqaq.Api.Tests.Integration;

/// <summary>
/// Calls the real API against a throwaway Postgres (Docker), with migrations applied on start.
/// Heavy: needs Docker. Skip with <c>--filter "FullyQualifiedName!~IntegrationTests"</c>.
/// </summary>
[TestClass]
public sealed class ApiIntegrationTests
{
    private static PostgreSqlContainer? database;
    private static WebApplicationFactory<Program>? factory;

    /// <summary>Starts Postgres once for the class and points the API at it.</summary>
    [ClassInitialize]
    public static async Task StartAsync(TestContext context)
    {
        database = new PostgreSqlBuilder("postgres:17-alpine").Build();
        await database.StartAsync();
        var connectionString = database.GetConnectionString();
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseEnvironment("Testing");
            host.UseSetting("ConnectionStrings:tahaqaq", connectionString);
            host.UseSetting("Database:ApplyMigrationsOnStartup", "true");
            // Keycloak is not running in tests; no ticket is ever checked against it here.
            host.UseSetting("services:keycloak:http:0", "http://localhost:8080");
            host.UseSetting("Keycloak:RequireHttpsMetadata", "false");
        });
    }

    /// <summary>Stops the API and removes the database container.</summary>
    [ClassCleanup]
    public static async Task StopAsync()
    {
        if (factory is not null)
        {
            await factory.DisposeAsync();
        }

        if (database is not null)
        {
            await database.DisposeAsync();
        }
    }

    /// <summary>The public verdict list comes from the seeded table: 8 steps, in scale order, in English.</summary>
    [TestMethod]
    public async Task ListVerdicts_English_ReturnsTheEightStepScaleInOrder()
    {
        var verdicts = await CreateClient().GetFromJsonAsync<List<VerdictModel>>("/api/v1/verdicts?locale=en");

        Assert.IsNotNull(verdicts);
        CollectionAssert.AreEqual(
            new[] { "TRUE", "MOSTLY_TRUE", "HALF_TRUE", "MOSTLY_FALSE", "FALSE", "MISLEADING", "SATIRE", "UNVERIFIABLE" },
            verdicts.Select(verdict => verdict.Code).ToArray());
        Assert.AreEqual("Mostly False", verdicts[3].Label);
    }

    /// <summary>A language we do not have (French) falls back to Arabic rather than a blank label.</summary>
    [TestMethod]
    public async Task ListVerdicts_UnknownLanguage_FallsBackToArabic()
    {
        var verdicts = await CreateClient().GetFromJsonAsync<List<VerdictModel>>("/api/v1/verdicts?locale=fr");

        Assert.IsNotNull(verdicts);
        Assert.AreEqual("صحيح", verdicts[0].Label);
    }

    /// <summary>Deny by default: an endpoint without AllowAnonymous refuses a caller with no ticket.</summary>
    [TestMethod]
    public async Task GetCurrentUser_NoTicket_Returns401()
    {
        var response = await CreateClient().GetAsync("/api/v1/me");

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>Gives a client for the API started in <see cref="StartAsync"/>.</summary>
    private static HttpClient CreateClient()
    {
        Assert.IsNotNull(factory, "The API was not started.");
        return factory.CreateClient();
    }
}
