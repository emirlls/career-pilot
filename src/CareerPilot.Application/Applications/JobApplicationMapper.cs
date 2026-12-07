using CareerPilot.Dtos.Applications;
using CareerPilot.Entities.Applications;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Applications;

public sealed class JobApplicationMapper : ITransientDependency
{
    public JobApplicationDto ToDto(JobApplication application) => new(
        application.Id,
        application.JobId,
        application.Position,
        application.CompanyName,
        application.Source,
        application.JobUrl,
        application.Notes,
        application.AppliedAt,
        application.FollowUpAt,
        application.Stage,
        application.StageHistory.OrderBy(entry => entry.ChangedAt)
            .Select(entry => new ApplicationStageHistoryDto(entry.Stage, entry.ChangedAt, entry.Note)).ToArray(),
        application.CreationTime);
}
