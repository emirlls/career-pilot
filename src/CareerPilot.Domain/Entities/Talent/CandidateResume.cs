using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Talent;

/// <summary>
/// One uploaded resume version of a company candidate: the file copy, its AI analysis (a draft a recruiter reviews
/// and approves) and whether the approved analysis has vectors for search. Two queues run on it: parsing and indexing.
/// </summary>
public class CandidateResume : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid CandidateId { get; private set; }
    public int Version { get; private set; }
    public string FileName { get; private set; } = default!;
    public string ContentType { get; private set; } = default!;
    public string BlobName { get; private set; } = default!;
    public string Sha256 { get; private set; } = default!;

    /// <summary>Kept explicitly: ABP leaves the creator of another tenant's record (a host user's upload) empty.</summary>
    public Guid UploadedByUserId { get; private set; }
    public long SizeInBytes { get; private set; }
    public DateTime UploadedAt { get; private set; }

    public ResumeParseStatus ParseStatus { get; private set; }
    public string? ExtractedTextBlobName { get; private set; }
    public string? ParsedResultJson { get; private set; }
    public string? ModelName { get; private set; }
    public string? PromptVersion { get; private set; }
    public string? FailureCode { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTime NextAttemptAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? ParsedAt { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }

    public CandidateIndexStatus IndexStatus { get; private set; }
    public int IndexAttemptCount { get; private set; }
    public DateTime? IndexNextAttemptAt { get; private set; }
    public DateTime? IndexStartedAt { get; private set; }
    public DateTime? IndexedAt { get; private set; }
    public string? EmbeddingModel { get; private set; }
    public string? IndexFailureCode { get; private set; }

    public bool IsLastParseAttempt => AttemptCount >= TalentConstants.MaxAttemptCount;

    public bool IsLastIndexAttempt => IndexAttemptCount >= TalentConstants.MaxAttemptCount;

    protected CandidateResume()
    {
    }

    public CandidateResume(
        Guid id,
        Guid tenantId,
        Guid candidateId,
        int version,
        string fileName,
        string contentType,
        string blobName,
        string sha256,
        long sizeInBytes,
        Guid uploadedByUserId,
        DateTime now
    ) : base(id)
    {
        if (version <= 0 || sizeInBytes <= 0)
        {
            throw new BusinessException(ExceptionCodes.CandidateResume.InvalidState);
        }

        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        CandidateId = Check.NotDefaultOrNull<Guid>(candidateId, nameof(candidateId));
        Version = version;
        FileName = Check.NotNullOrWhiteSpace(fileName, nameof(fileName), ResumeDocumentConstants.FileNameMaxLength);
        ContentType = Check.NotNullOrWhiteSpace(contentType, nameof(contentType), ResumeDocumentConstants.ContentTypeMaxLength);
        BlobName = Check.NotNullOrWhiteSpace(blobName, nameof(blobName), ResumeDocumentConstants.BlobNameMaxLength);
        Sha256 = Check.NotNullOrWhiteSpace(sha256, nameof(sha256), ResumeDocumentConstants.Sha256Length);
        SizeInBytes = sizeInBytes;
        UploadedByUserId = Check.NotDefaultOrNull<Guid>(uploadedByUserId, nameof(uploadedByUserId));
        UploadedAt = now;
        ParseStatus = ResumeParseStatus.Pending;
        NextAttemptAt = now;
        IndexStatus = CandidateIndexStatus.NotIndexed;
    }

    public bool CanStartParse(DateTime now, DateTime staleBefore)
    {
        return (ParseStatus == ResumeParseStatus.Pending && NextAttemptAt <= now)
               || (ParseStatus == ResumeParseStatus.Processing && StartedAt <= staleBefore);
    }

    public void StartParse(DateTime now, DateTime staleBefore)
    {
        if (!CanStartParse(now, staleBefore))
        {
            throw InvalidState();
        }

        AttemptCount++;
        ParseStatus = ResumeParseStatus.Processing;
        StartedAt = now;
        FailureCode = null;
    }

    public void CompleteParse(string extractedTextBlobName, string parsedResultJson, string modelName, string promptVersion, DateTime now)
    {
        EnsureParseStatus(ResumeParseStatus.Processing);
        ExtractedTextBlobName = Check.NotNullOrWhiteSpace(
            extractedTextBlobName, nameof(extractedTextBlobName), ResumeParseConstants.ExtractedTextBlobNameMaxLength);
        ParsedResultJson = Check.NotNullOrWhiteSpace(parsedResultJson, nameof(parsedResultJson), ResumeParseConstants.ParsedResultJsonMaxLength);
        ModelName = Check.NotNullOrWhiteSpace(modelName, nameof(modelName), ResumeParseConstants.ModelNameMaxLength);
        PromptVersion = Check.NotNullOrWhiteSpace(promptVersion, nameof(promptVersion), ResumeParseConstants.PromptVersionMaxLength);
        ParseStatus = ResumeParseStatus.Completed;
        ParsedAt = now;
    }

    public void RetryOrFailParse(string failureCode, DateTime now)
    {
        EnsureParseStatus(ResumeParseStatus.Processing);
        if (IsLastParseAttempt)
        {
            FailParse(failureCode, now);
            return;
        }

        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), ResumeParseConstants.FailureCodeMaxLength);
        NextAttemptAt = now.AddMinutes(Math.Pow(2, AttemptCount - 1));
        StartedAt = null;
        ParseStatus = ResumeParseStatus.Pending;
    }

    public void FailParse(string failureCode, DateTime now)
    {
        EnsureParseStatus(ResumeParseStatus.Processing);
        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), ResumeParseConstants.FailureCodeMaxLength);
        ParseStatus = ResumeParseStatus.Failed;
        ParsedAt = now;
    }

    /// <summary>A failed analysis can be queued again from the start.</summary>
    public void RequeueParse(DateTime now)
    {
        EnsureParseStatus(ResumeParseStatus.Failed);
        AttemptCount = 0;
        FailureCode = null;
        StartedAt = null;
        NextAttemptAt = now;
        ParseStatus = ResumeParseStatus.Pending;
    }

    public void UpdateDraft(string parsedResultJson)
    {
        EnsureParseStatus(ResumeParseStatus.Completed);
        if (string.IsNullOrWhiteSpace(parsedResultJson) || parsedResultJson.Length > ResumeParseConstants.ParsedResultJsonMaxLength)
        {
            throw new BusinessException(ExceptionCodes.CandidateResume.InvalidDraft);
        }

        ParsedResultJson = parsedResultJson;
    }

    /// <summary>A person approves the reviewed draft; only then is it searched, so it is queued for indexing.</summary>
    public void Approve(Guid approvedByUserId, DateTime now)
    {
        EnsureParseStatus(ResumeParseStatus.Completed);
        ApprovedByUserId = Check.NotDefaultOrNull<Guid>(approvedByUserId, nameof(approvedByUserId));
        ApprovedAt = now;
        ParseStatus = ResumeParseStatus.Approved;
        IndexStatus = CandidateIndexStatus.Pending;
        IndexAttemptCount = 0;
        IndexNextAttemptAt = now;
    }

    public bool CanStartIndex(DateTime now, DateTime staleBefore)
    {
        return (IndexStatus == CandidateIndexStatus.Pending && IndexNextAttemptAt <= now)
               || (IndexStatus == CandidateIndexStatus.Processing && IndexStartedAt <= staleBefore);
    }

    public void StartIndex(DateTime now, DateTime staleBefore)
    {
        if (!CanStartIndex(now, staleBefore))
        {
            throw InvalidState();
        }

        IndexAttemptCount++;
        IndexStatus = CandidateIndexStatus.Processing;
        IndexStartedAt = now;
        IndexFailureCode = null;
    }

    public void CompleteIndex(string embeddingModel, DateTime now)
    {
        EnsureIndexing();
        EmbeddingModel = Check.NotNullOrWhiteSpace(embeddingModel, nameof(embeddingModel), JobMatchConstants.ModelNameMaxLength);
        IndexStatus = CandidateIndexStatus.Indexed;
        IndexedAt = now;
    }

    public void RetryOrFailIndex(string failureCode, DateTime now)
    {
        EnsureIndexing();
        if (IsLastIndexAttempt)
        {
            FailIndex(failureCode);
            return;
        }

        IndexFailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), ResumeParseConstants.FailureCodeMaxLength);
        IndexNextAttemptAt = now.AddMinutes(Math.Pow(2, IndexAttemptCount - 1));
        IndexStartedAt = null;
        IndexStatus = CandidateIndexStatus.Pending;
    }

    public void FailIndex(string failureCode)
    {
        EnsureIndexing();
        IndexFailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), ResumeParseConstants.FailureCodeMaxLength);
        IndexStatus = CandidateIndexStatus.Failed;
    }

    /// <summary>Queues the approved analysis for indexing again (after a failure or an embedding model change).</summary>
    public void RequeueIndex(DateTime now)
    {
        if (ParseStatus != ResumeParseStatus.Approved || IndexStatus is CandidateIndexStatus.Pending or CandidateIndexStatus.Processing)
        {
            throw InvalidState();
        }

        IndexStatus = CandidateIndexStatus.Pending;
        IndexAttemptCount = 0;
        IndexFailureCode = null;
        IndexNextAttemptAt = now;
    }

    private void EnsureParseStatus(ResumeParseStatus expected)
    {
        if (ParseStatus != expected)
        {
            throw InvalidState();
        }
    }

    private void EnsureIndexing()
    {
        if (IndexStatus != CandidateIndexStatus.Processing)
        {
            throw InvalidState();
        }
    }

    private static BusinessException InvalidState() => new(ExceptionCodes.CandidateResume.InvalidState);
}
