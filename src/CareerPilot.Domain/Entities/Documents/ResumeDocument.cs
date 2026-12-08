using System;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Documents;

/// <summary>
/// Metadata of an uploaded resume; the file itself lives in the <see cref="Blobs.ResumeDocumentContainer"/>.
/// Personal resumes have no tenant.
/// </summary>
public class ResumeDocument : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public string FileName { get; private set; } = default!;
    public string ContentType { get; private set; } = default!;
    public string BlobName { get; private set; } = default!;
    public string Sha256 { get; private set; } = default!;
    public long SizeInBytes { get; private set; }
    public DateTime UploadedAt { get; private set; }
    public int CurrentParseVersion { get; private set; }

    /// <summary>The resume used when the user does not pick one (matching, applications); at most one per user.</summary>
    public bool IsDefault { get; private set; }

    protected ResumeDocument()
    {
    }

    public ResumeDocument(
        Guid id,
        Guid userId,
        string fileName,
        string contentType,
        string blobName,
        string sha256,
        long sizeInBytes,
        DateTime uploadedAt
    ) : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        FileName = Check.NotNullOrWhiteSpace(fileName, nameof(fileName), ResumeDocumentConstants.FileNameMaxLength);
        ContentType = Check.NotNullOrWhiteSpace(contentType, nameof(contentType), ResumeDocumentConstants.ContentTypeMaxLength);
        BlobName = Check.NotNullOrWhiteSpace(blobName, nameof(blobName), ResumeDocumentConstants.BlobNameMaxLength);
        Sha256 = Check.NotNullOrWhiteSpace(sha256, nameof(sha256), ResumeDocumentConstants.Sha256Length);
        if (sizeInBytes <= 0)
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.Empty);
        }

        if (sizeInBytes > ResumeDocumentConstants.MaxSizeInBytes)
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.TooLarge)
                .WithData(ExceptionDataKeys.MaxSizeInMegabytes, ResumeDocumentConstants.MaxSizeInMegabytes);
        }

        SizeInBytes = sizeInBytes;
        UploadedAt = uploadedAt;
    }

    internal void MarkAsDefault()
    {
        IsDefault = true;
    }

    internal void ClearDefault()
    {
        IsDefault = false;
    }

    public int StartNextParseVersion()
    {
        CurrentParseVersion++;
        return CurrentParseVersion;
    }
}
