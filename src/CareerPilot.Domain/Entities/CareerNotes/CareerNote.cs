using System;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.CareerNotes;

/// <summary>
/// A free-text note the user keeps about their career (achievements, interview impressions, plans). Notes are one of
/// the sources the career assistant may search and cite; they are never shared.
/// </summary>
public class CareerNote : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }

    /// <summary>An optional saved personal job the note is about.</summary>
    public Guid? JobId { get; private set; }

    public string Title { get; private set; } = default!;
    public string Content { get; private set; } = default!;

    protected CareerNote()
    {
    }

    public CareerNote(Guid id, Guid? tenantId, Guid userId, Guid? jobId, string title, string content) : base(id)
    {
        TenantId = tenantId;
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        Update(jobId, title, content);
    }

    public void Update(Guid? jobId, string title, string content)
    {
        if (string.IsNullOrWhiteSpace(title)
            || string.IsNullOrWhiteSpace(content)
            || title.Trim().Length > CareerNoteConstants.TitleMaxLength
            || content.Trim().Length > CareerNoteConstants.ContentMaxLength
            || jobId == Guid.Empty)
        {
            throw new BusinessException(ExceptionCodes.CareerNote.InvalidInput);
        }

        JobId = jobId;
        Title = title.Trim();
        Content = content.Trim();
    }
}
