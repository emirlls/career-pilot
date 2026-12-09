using CareerPilot.Entities.AiTasks;
using CareerPilot.Entities.CareerNotes;
using CareerPilot.Entities.Companies;
using CareerPilot.Entities.Consents;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Entities.Interviews;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Matching;
using CareerPilot.Entities.Notifications;
using CareerPilot.Entities.Talent;
using CareerPilot.Repositories.AiTasks;
using CareerPilot.Repositories.CareerNotes;
using CareerPilot.Repositories.Companies;
using CareerPilot.Repositories.Consents;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.IndividualProfiles;
using CareerPilot.Repositories.Interviews;
using CareerPilot.Repositories.JobApplications;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Matching;
using CareerPilot.Repositories.Notifications;
using CareerPilot.Repositories.Talent;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace CareerPilot.EntityFrameworkCore;

[DependsOn(
    typeof(CareerPilotDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class CareerPilotEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<CareerPilotDbContext>(options =>
        {
            options.AddDefaultRepositories<ICareerPilotDbContext>();

            options.AddRepository<IndividualProfile, EfCoreIndividualProfileRepository>();
            options.AddRepository<CompanyMembership, EfCoreCompanyMembershipRepository>();
            options.AddRepository<CompanyInvitation, EfCoreCompanyInvitationRepository>();
            options.AddRepository<AiTask, EfCoreAiTaskRepository>();
            options.AddRepository<ResumeDocument, EfCoreResumeDocumentRepository>();
            options.AddRepository<ResumeParse, EfCoreResumeParseRepository>();
            options.AddRepository<Job, EfCoreJobRepository>();
            options.AddRepository<JobApplication, EfCoreJobApplicationRepository>();
            options.AddRepository<UserConsent, EfCoreUserConsentRepository>();
            options.AddRepository<TextEmbedding, EfCoreTextEmbeddingRepository>();
            options.AddRepository<JobMatch, EfCoreJobMatchRepository>();
            options.AddRepository<CareerNote, EfCoreCareerNoteRepository>();
            options.AddRepository<Notification, EfCoreNotificationRepository>();
            options.AddRepository<InterviewPractice, EfCoreInterviewPracticeRepository>();
            options.AddRepository<Candidate, EfCoreCandidateRepository>();
            options.AddRepository<CandidateResume, EfCoreCandidateResumeRepository>();
            options.AddRepository<CandidateNote, EfCoreCandidateNoteRepository>();
            options.AddRepository<PipelineEntry, EfCorePipelineEntryRepository>();
            options.AddRepository<CandidateEvaluation, EfCoreCandidateEvaluationRepository>();
            options.AddRepository<CandidateFitScore, EfCoreCandidateFitScoreRepository>();
            options.AddRepository<TalentAuditEntry, EfCoreTalentAuditEntryRepository>();
        });
    }
}
