using System.Linq;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Entities.JobApplications;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.JobApplications;

public class JobApplicationMapper : ITransientDependency
{
    public JobApplicationDto ToDto(JobApplication application)
    {
        return new JobApplicationDto(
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
            application.StageHistory
                .OrderBy(history => history.ChangedAt)
                .Select(history => new JobApplicationStageHistoryDto(history.Stage, history.ChangedAt, history.Note))
                .ToList(),
            application.CreationTime
        );
    }
}
