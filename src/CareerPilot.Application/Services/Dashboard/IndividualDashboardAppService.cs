using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Dashboard;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Enums;
using CareerPilot.Permissions.MyAccount;
using CareerPilot.Repositories.AiTasks;
using CareerPilot.Repositories.CareerNotes;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.Interviews;
using CareerPilot.Repositories.JobApplications;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Matching;
using CareerPilot.Services.MyAccount;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Users;

namespace CareerPilot.Services.Dashboard;

/// <summary>The individual user's overview, built from their own records only.</summary>
[Authorize]
public class IndividualDashboardAppService : CareerPilotAppService, IIndividualDashboardAppService
{
    private static readonly ApplicationStage[] InactiveStages = [ApplicationStage.Saved, ApplicationStage.Rejected, ApplicationStage.Withdrawn];
    private static readonly ApplicationStage[] ClosedStages = [ApplicationStage.Rejected, ApplicationStage.Withdrawn];

    private readonly IMyAccountAppService _iMyAccountAppService;
    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly IResumeParseRepository _iResumeParseRepository;
    private readonly IJobApplicationRepository _iJobApplicationRepository;
    private readonly IJobRepository _iJobRepository;
    private readonly IJobMatchRepository _iJobMatchRepository;
    private readonly ICareerNoteRepository _iCareerNoteRepository;
    private readonly IInterviewPracticeRepository _iInterviewPracticeRepository;
    private readonly IAiTaskRepository _iAiTaskRepository;

    public IndividualDashboardAppService(
        IMyAccountAppService myAccountAppService,
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository,
        IJobMatchRepository jobMatchRepository,
        ICareerNoteRepository careerNoteRepository,
        IInterviewPracticeRepository interviewPracticeRepository,
        IAiTaskRepository aiTaskRepository
    )
    {
        _iMyAccountAppService = myAccountAppService;
        _iResumeDocumentRepository = resumeDocumentRepository;
        _iResumeParseRepository = resumeParseRepository;
        _iJobApplicationRepository = jobApplicationRepository;
        _iJobRepository = jobRepository;
        _iJobMatchRepository = jobMatchRepository;
        _iCareerNoteRepository = careerNoteRepository;
        _iInterviewPracticeRepository = interviewPracticeRepository;
        _iAiTaskRepository = aiTaskRepository;
    }

    [Authorize(MyAccountPermissions.Default)]
    public async Task<IndividualDashboardDto> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var practices = await _iInterviewPracticeRepository.GetAllOwnedAsync(userId, cancellationToken);
        var questions = practices.SelectMany(p => p.Questions).ToList();

        return new IndividualDashboardDto(
            await _iMyAccountAppService.GetOnboardingAsync(cancellationToken),
            await GetResumesAsync(userId, cancellationToken),
            BuildApplications(await _iJobApplicationRepository.GetAllOwnedAsync(userId, cancellationToken), Clock.Now),
            await _iJobRepository.GetPersonalCountAsync(userId, cancellationToken),
            await _iCareerNoteRepository.GetOwnedCountAsync(userId, cancellationToken: cancellationToken),
            new DashboardInterviewDto(practices.Count, questions.Count(q => q.AnsweredAt.HasValue), questions.Count),
            await GetRecentMatchesAsync(userId, cancellationToken),
            await _iAiTaskRepository.GetOwnedUnfinishedCountAsync(userId, cancellationToken)
        );
    }

    private async Task<DashboardResumeDto> GetResumesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var count = await _iResumeDocumentRepository.GetOwnedCountAsync(userId, cancellationToken);
        var document = await _iResumeDocumentRepository.FindDefaultAsync(userId, cancellationToken);
        if (document is null)
        {
            return new DashboardResumeDto(count, null, null, null, false);
        }

        var parses = await _iResumeParseRepository.GetOwnedListByDocumentAsync(document.Id, userId, cancellationToken);
        var latest = parses.MaxBy(p => p.Version);
        return new DashboardResumeDto(
            count,
            document.Id,
            document.FileName,
            latest?.Status,
            parses.Any(p => p.Status == ResumeParseStatus.Approved));
    }

    private static DashboardApplicationsDto BuildApplications(IReadOnlyList<JobApplication> applications, DateTime now)
    {
        var byStage = Enum.GetValues<ApplicationStage>()
            .Select(stage => new DashboardStageCountDto(stage, applications.Count(a => a.Stage == stage)))
            .ToList();

        var followUpLimit = now.AddDays(DashboardConstants.FollowUpWindowDays);
        var followUps = applications
            .Where(a => a.FollowUpAt.HasValue && a.FollowUpAt.Value <= followUpLimit && !ClosedStages.Contains(a.Stage))
            .OrderBy(a => a.FollowUpAt)
            .Take(DashboardConstants.MaxFollowUps)
            .Select(a => new DashboardFollowUpDto(a.Id, a.Position, a.CompanyName, a.Stage, a.FollowUpAt!.Value, a.FollowUpAt.Value < now))
            .ToList();

        var stageChanges = applications
            .SelectMany(a => a.StageHistory.Select(h => (Application: a, History: h)))
            .OrderByDescending(c => c.History.ChangedAt)
            .Take(DashboardConstants.MaxRecentStageChanges)
            .Select(c => new DashboardStageChangeDto(c.Application.Id, c.Application.Position, c.Application.CompanyName, c.History.Stage, c.History.ChangedAt))
            .ToList();

        return new DashboardApplicationsDto(
            applications.Count,
            applications.Count(a => !InactiveStages.Contains(a.Stage)),
            byStage,
            followUps,
            stageChanges);
    }

    private async Task<IReadOnlyList<DashboardMatchDto>> GetRecentMatchesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var matches = await _iJobMatchRepository.GetOwnedListAsync(userId, null, null, 0, DashboardConstants.MaxRecentMatches, cancellationToken);
        var jobIds = matches.Select(m => m.JobId).Distinct().ToList();
        var titles = jobIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await _iJobRepository.GetListAsync(j => jobIds.Contains(j.Id), cancellationToken: cancellationToken)).ToDictionary(j => j.Id, j => j.Title);

        return matches
            .Select(m => new DashboardMatchDto(m.Id, m.JobId, titles.GetValueOrDefault(m.JobId), m.Status, m.OverallScore, m.CreationTime))
            .ToList();
    }
}
