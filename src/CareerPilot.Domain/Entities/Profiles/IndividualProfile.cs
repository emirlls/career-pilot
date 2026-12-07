using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace CareerPilot.Entities.Profiles;

public sealed class IndividualProfile : FullAuditedAggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? Location { get; private set; }
    public string? Summary { get; private set; }
    public string? CareerGoal { get; private set; }
    public string? WorkPreference { get; private set; }

    private IndividualProfile() { }

    public IndividualProfile(Guid id, Guid userId, string firstName, string lastName) : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        SetName(firstName, lastName);
    }

    public void Update(string firstName, string lastName, string? location, string? summary,
        string? careerGoal, string? workPreference)
    {
        SetName(firstName, lastName);
        Location = Check.Length(location?.Trim(), nameof(location), 120);
        Summary = Check.Length(summary?.Trim(), nameof(summary), 2000);
        CareerGoal = Check.Length(careerGoal?.Trim(), nameof(careerGoal), 500);
        WorkPreference = Check.Length(workPreference?.Trim(), nameof(workPreference), 80);
    }

    private void SetName(string firstName, string lastName)
    {
        FirstName = Check.NotNullOrWhiteSpace(firstName, nameof(firstName), 100).Trim();
        LastName = Check.NotNullOrWhiteSpace(lastName, nameof(lastName), 100).Trim();
    }
}
