using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Documents;

public sealed class ResumeDocument : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string BlobName { get; private set; } = string.Empty;
    public string Sha256 { get; private set; } = string.Empty;
    public long SizeInBytes { get; private set; }
    public DateTime UploadedAt { get; private set; }
    public int CurrentParseVersion { get; private set; }

    private ResumeDocument() { }

    public ResumeDocument(Guid id, Guid userId, string fileName, string contentType,
        string blobName, string sha256, long sizeInBytes, DateTime uploadedAt) : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        FileName = Check.NotNullOrWhiteSpace(fileName, nameof(fileName), 255);
        ContentType = Check.NotNullOrWhiteSpace(contentType, nameof(contentType), 100);
        BlobName = Check.NotNullOrWhiteSpace(blobName, nameof(blobName), 100);
        Sha256 = Check.NotNullOrWhiteSpace(sha256, nameof(sha256), 64);
        if (sizeInBytes is <= 0 or > DocumentConstants.MaxResumeSizeInBytes)
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFile);
        }

        SizeInBytes = sizeInBytes;
        UploadedAt = uploadedAt;
    }

    public int StartNextParseVersion()
    {
        CurrentParseVersion++;
        return CurrentParseVersion;
    }
}
