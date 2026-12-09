using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Talent;

/// <summary>
/// A candidate in one company's talent pool. The record and everything under it (resume copies, notes, pipeline,
/// evaluations) belong to that company tenant only and are never shared with another company. A candidate who
/// applied to a posting is linked to the applicant's account (<see cref="ApplicantUserId"/>) only to recognise them
/// when they apply again; the link goes when the applicant deletes their personal data, the company's copy stays.
/// </summary>
public class Candidate : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    /// <summary>Letters are stored as they are (not escaped), so a tag can be matched in the stored JSON.</summary>
    public static readonly JsonSerializerOptions TagsJsonOptions = new() { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };

    public Guid? TenantId { get; private set; }
    public string FullName { get; private set; } = default!;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Location { get; private set; }
    public string? Headline { get; private set; }
    public CandidateSource Source { get; private set; }
    public string? SourceDetail { get; private set; }
    public string TagsJson { get; private set; } = JobConstants.EmptyJsonArray;
    public CandidateStatus Status { get; private set; }

    /// <summary>The latest approved resume version: the one search and matching use.</summary>
    public Guid? CurrentResumeId { get; private set; }

    /// <summary>The account of a candidate who applied to a posting; empty for candidates the company added.</summary>
    public Guid? ApplicantUserId { get; private set; }

    protected Candidate()
    {
    }

    public Candidate(
        Guid id,
        Guid tenantId,
        string fullName,
        string? email,
        string? phone,
        string? location,
        string? headline,
        CandidateSource source,
        string? sourceDetail,
        IEnumerable<string>? tags
    ) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        Update(fullName, email, phone, location, headline, source, sourceDetail, tags);
        Status = CandidateStatus.Active;
    }

    public void Update(
        string fullName,
        string? email,
        string? phone,
        string? location,
        string? headline,
        CandidateSource source,
        string? sourceDetail,
        IEnumerable<string>? tags
    )
    {
        if (string.IsNullOrWhiteSpace(fullName) || !Enum.IsDefined(source))
        {
            throw Invalid();
        }

        FullName = Required(fullName, TalentConstants.FullNameMaxLength);
        Email = Optional(email, TalentConstants.EmailMaxLength);
        if (Email is not null && (!Email.Contains('@') || Email.Any(char.IsWhiteSpace)))
        {
            throw Invalid();
        }

        Phone = Optional(phone, TalentConstants.PhoneMaxLength);
        Location = Optional(location, TalentConstants.LocationMaxLength);
        Headline = Optional(headline, TalentConstants.HeadlineMaxLength);
        Source = source;
        SourceDetail = Optional(sourceDetail, TalentConstants.SourceDetailMaxLength);
        TagsJson = JsonSerializer.Serialize(NormalizeTags(tags), TagsJsonOptions);
    }

    public IReadOnlyList<string> GetTags()
    {
        return JsonSerializer.Deserialize<List<string>>(TagsJson, TagsJsonOptions) ?? [];
    }

    public void Archive()
    {
        EnsureActive();
        Status = CandidateStatus.Archived;
    }

    public void Restore()
    {
        if (Status != CandidateStatus.Archived)
        {
            throw new BusinessException(ExceptionCodes.Candidate.InvalidInput);
        }

        Status = CandidateStatus.Active;
    }

    public void LinkApplicant(Guid userId)
    {
        ApplicantUserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
    }

    public void UnlinkApplicant()
    {
        ApplicantUserId = null;
    }

    public void UseResume(Guid resumeId)
    {
        CurrentResumeId = Check.NotDefaultOrNull<Guid>(resumeId, nameof(resumeId));
    }

    /// <summary>Nothing new (resumes, notes, positions) is added to an archived candidate.</summary>
    public void EnsureActive()
    {
        if (Status != CandidateStatus.Active)
        {
            throw new BusinessException(ExceptionCodes.Candidate.Archived);
        }
    }

    /// <summary>Trimmed, case-insensitively distinct tags in their first spelling.</summary>
    public static IReadOnlyList<string> NormalizeTags(IEnumerable<string>? tags)
    {
        var normalized = (tags ?? [])
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .DistinctBy(t => t.ToUpperInvariant())
            .ToList();
        if (normalized.Count > TalentConstants.MaxTags || normalized.Any(t => t.Length > TalentConstants.TagMaxLength))
        {
            throw Invalid();
        }

        return normalized;
    }

    private static string Required(string value, int maxLength)
    {
        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : throw Invalid();
    }

    private static string? Optional(string? value, int maxLength)
    {
        return string.IsNullOrWhiteSpace(value) ? null : Required(value, maxLength);
    }

    private static BusinessException Invalid() => new(ExceptionCodes.Candidate.InvalidInput);
}
