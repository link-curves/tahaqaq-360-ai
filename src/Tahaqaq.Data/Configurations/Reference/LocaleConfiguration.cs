using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tahaqaq.Data.Converters;
using Tahaqaq.Data.Entities.Reference;
using Tahaqaq.Data.Seeds;

namespace Tahaqaq.Data.Configurations.Reference;

/// <summary>Table settings for <see cref="Locale"/>: table <c>locales</c>, labels as JSON, Arabic and English seeded.</summary>
public sealed class LocaleConfiguration : IEntityTypeConfiguration<Locale>
{
    /// <summary>Applies the table name, key, column types and starting rows.</summary>
    public void Configure(EntityTypeBuilder<Locale> builder)
    {
        builder.ToTable("locales");
        builder.HasKey(locale => locale.Code);
        builder.Property(locale => locale.Code).HasColumnName("code").HasMaxLength(8);
        builder.Property(locale => locale.Labels).HasColumnName("labels").HasColumnType("jsonb")
            .HasConversion(new LocalizedTextJsonConverter(), new LocalizedTextComparer());
        builder.Property(locale => locale.Position).HasColumnName("position");
        builder.Property(locale => locale.IsActive).HasColumnName("is_active");
        builder.HasData(ReferenceSeeds.Locales);
    }
}
