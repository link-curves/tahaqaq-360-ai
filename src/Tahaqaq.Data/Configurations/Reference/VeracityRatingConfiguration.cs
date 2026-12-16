using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tahaqaq.Data.Converters;
using Tahaqaq.Data.Entities.Reference;
using Tahaqaq.Data.Seeds;

namespace Tahaqaq.Data.Configurations.Reference;

/// <summary>Table settings for <see cref="VeracityRating"/>: table <c>veracity_ratings</c>, the 8 verdicts seeded.</summary>
public sealed class VeracityRatingConfiguration : IEntityTypeConfiguration<VeracityRating>
{
    /// <summary>Applies the table name, key, column types and starting rows.</summary>
    public void Configure(EntityTypeBuilder<VeracityRating> builder)
    {
        builder.ToTable("veracity_ratings");
        builder.HasKey(rating => rating.Code);
        builder.Property(rating => rating.Code).HasColumnName("code").HasMaxLength(32);
        builder.Property(rating => rating.Labels).HasColumnName("labels").HasColumnType("jsonb")
            .HasConversion(new LocalizedTextJsonConverter(), new LocalizedTextComparer());
        builder.Property(rating => rating.Descriptions).HasColumnName("descriptions").HasColumnType("jsonb")
            .HasConversion(new LocalizedTextJsonConverter(), new LocalizedTextComparer());
        builder.Property(rating => rating.Position).HasColumnName("position");
        builder.Property(rating => rating.IsActive).HasColumnName("is_active");
        builder.HasData(ReferenceSeeds.Verdicts);
    }
}
