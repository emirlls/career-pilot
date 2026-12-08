using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace CareerPilot.Entities.Consents;

/// <summary>
/// A user's decision on one consent text. One record per user and type: accepting a newer version updates it,
/// withdrawing keeps the record with <see cref="WithdrawnAt"/> so the history of the decision is not lost.
/// Consents belong to the global account, not to a company tenant.
/// </summary>
public class UserConsent : AuditedAggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public ConsentType Type { get; private set; }
    public string Version { get; private set; } = default!;
    public DateTime AcceptedAt { get; private set; }
    public DateTime? WithdrawnAt { get; private set; }

    protected UserConsent()
    {
    }

    public UserConsent(Guid id, Guid userId, ConsentType type, string version, DateTime acceptedAt) : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        Type = type;
        Accept(version, acceptedAt);
    }

    public bool IsGranted(string currentVersion) => WithdrawnAt is null && Version == currentVersion;

    public void Accept(string version, DateTime acceptedAt)
    {
        Version = Check.NotNullOrWhiteSpace(version, nameof(version), ConsentConstants.VersionMaxLength);
        AcceptedAt = acceptedAt;
        WithdrawnAt = null;
    }

    public void Withdraw(DateTime withdrawnAt)
    {
        WithdrawnAt ??= withdrawnAt;
    }
}
