using Microsoft.EntityFrameworkCore;
using Tahaqaq.Data.Entities.Reference;

namespace Tahaqaq.Data;

/// <summary>
/// The one door to the Tahaqaq database. Every table is listed here, and the
/// table settings are picked up from the <c>Configurations</c> folder.
/// Example: <c>db.VeracityRatings</c> gives the 8 verdicts.
/// </summary>
public sealed class TahaqaqDbContext(DbContextOptions<TahaqaqDbContext> options) : DbContext(options)
{
    /// <summary>The languages the site publishes in (Arabic, English).</summary>
    public DbSet<Locale> Locales => Set<Locale>();

    /// <summary>The 8-value verdict scale (True, Mostly true, ..., Unverifiable).</summary>
    public DbSet<VeracityRating> VeracityRatings => Set<VeracityRating>();

    /// <summary>
    /// Loads every table setting class in this project, so a new table only needs
    /// its own configuration file, never a change here.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TahaqaqDbContext).Assembly);
    }
}
