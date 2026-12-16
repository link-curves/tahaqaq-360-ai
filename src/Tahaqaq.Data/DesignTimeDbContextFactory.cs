using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Tahaqaq.Data;

/// <summary>
/// Used only by the <c>dotnet ef</c> tool when it creates a migration.
/// Creating a migration never connects to a database, so the address below is a placeholder.
/// Example: <c>dotnet ef migrations add AddClaims --project src/Tahaqaq.Data</c>.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TahaqaqDbContext>
{
    /// <summary>Builds a context pointed at a placeholder local database.</summary>
    public TahaqaqDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TahaqaqDbContext>()
            .UseNpgsql("Host=localhost;Database=tahaqaq_design_time")
            .Options;
        return new TahaqaqDbContext(options);
    }
}
