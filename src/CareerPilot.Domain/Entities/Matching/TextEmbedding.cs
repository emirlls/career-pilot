using System;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Matching;

/// <summary>
/// The embedding of one passage of a resume or one requirement of a job. The text itself is not stored again: the
/// content hash identifies it inside its source. Owner, tenant, source, model and input version are kept with
/// every vector, so retrieval is always filtered by scope and vectors of another model are never compared.
/// </summary>
public class TextEmbedding : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public EmbeddingSourceType SourceType { get; private set; }
    public Guid SourceId { get; private set; }
    public string ContentHash { get; private set; } = default!;
    public string ModelName { get; private set; } = default!;
    public string InputVersion { get; private set; } = default!;

    /// <summary>Unit-length vector of <see cref="EmbeddingConstants.Dimensions"/> values.</summary>
    public float[] Vector { get; private set; } = [];

    protected TextEmbedding()
    {
    }

    public TextEmbedding(
        Guid id,
        Guid? tenantId,
        Guid ownerUserId,
        EmbeddingSourceType sourceType,
        Guid sourceId,
        string contentHash,
        string modelName,
        string inputVersion,
        float[] vector
    ) : base(id)
    {
        if (!Enum.IsDefined(sourceType) || vector.Length != EmbeddingConstants.Dimensions || !vector.All(float.IsFinite))
        {
            throw new BusinessException(ExceptionCodes.JobMatch.InvalidInput);
        }

        TenantId = tenantId;
        OwnerUserId = Check.NotDefaultOrNull<Guid>(ownerUserId, nameof(ownerUserId));
        SourceType = sourceType;
        SourceId = Check.NotDefaultOrNull<Guid>(sourceId, nameof(sourceId));
        ContentHash = Check.Length(
            Check.NotNullOrWhiteSpace(contentHash, nameof(contentHash)), nameof(contentHash),
            EmbeddingConstants.ContentHashLength, EmbeddingConstants.ContentHashLength)!;
        ModelName = Check.NotNullOrWhiteSpace(modelName, nameof(modelName), EmbeddingConstants.ModelNameMaxLength);
        InputVersion = Check.NotNullOrWhiteSpace(inputVersion, nameof(inputVersion), EmbeddingConstants.InputVersionMaxLength);
        Vector = vector;
    }
}
