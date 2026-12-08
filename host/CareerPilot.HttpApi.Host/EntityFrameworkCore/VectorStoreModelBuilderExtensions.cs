using CareerPilot.Constants;
using CareerPilot.Entities.Matching;
using CareerPilot.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pgvector;

namespace CareerPilot.EntityFrameworkCore;

/// <summary>
/// Stores embeddings in PostgreSQL as pgvector <c>vector(1024)</c> with an HNSW cosine index. The module maps the
/// vector provider-neutrally (bytes); this host runs on PostgreSQL, so it replaces that mapping.
/// </summary>
public static class VectorStoreModelBuilderExtensions
{
    private static readonly ValueConverter<float[], Vector> ToPgvector = new(
        vector => new Vector(vector),
        vector => vector.ToArray()
    );

    public static void ConfigureCareerPilotVectorStore(this ModelBuilder builder)
    {
        builder.HasPostgresExtension(DatabaseConstants.Vectors.Extension);

        builder.Entity<TextEmbedding>(entity =>
        {
            entity.Property(e => e.Vector)
                .HasConversion(ToPgvector, EmbeddingVectorConversions.Comparer)
                .HasColumnType($"{DatabaseConstants.Vectors.Extension}({EmbeddingConstants.Dimensions})");

            entity.HasIndex(e => e.Vector)
                .HasDatabaseName(DatabaseConstants.Indexes.TextEmbeddingVector)
                .HasMethod(DatabaseConstants.Vectors.IndexMethod)
                .HasOperators(DatabaseConstants.Vectors.CosineOperators);
        });
    }
}
