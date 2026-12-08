using CareerPilot.Constants;
using CareerPilot.Entities.Matching;
using CareerPilot.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Matching;

public class TextEmbeddingConfiguration : IEntityTypeConfiguration<TextEmbedding>
{
    public void Configure(EntityTypeBuilder<TextEmbedding> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.TextEmbeddings, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(e => e.SourceType).HasConversion<string>().HasMaxLength(EmbeddingConstants.SourceTypeMaxLength).IsRequired();
        builder.Property(e => e.ContentHash).IsRequired().HasMaxLength(EmbeddingConstants.ContentHashLength).IsFixedLength();
        builder.Property(e => e.ModelName).IsRequired().HasMaxLength(EmbeddingConstants.ModelNameMaxLength);
        builder.Property(e => e.InputVersion).IsRequired().HasMaxLength(EmbeddingConstants.InputVersionMaxLength);
        builder.Property(e => e.Vector)
            .IsRequired()
            .HasConversion(EmbeddingVectorConversions.ToBytes, EmbeddingVectorConversions.Comparer);

        // Every lookup is "this owner's vectors of this source, made by this model": the scope comes first.
        builder.HasIndex(e => new { e.OwnerUserId, e.SourceType, e.SourceId, e.ModelName, e.InputVersion, e.ContentHash }).IsUnique();
        builder.HasIndex(e => new { e.SourceType, e.SourceId });
    }
}
