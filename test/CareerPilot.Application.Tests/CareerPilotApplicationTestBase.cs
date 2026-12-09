using System;
using System.IO;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Processors;
using CareerPilot.Services.AiTasks;
using CareerPilot.Services.CareerAssistant;
using CareerPilot.Services.CareerNotes;
using CareerPilot.Services.Dashboard;
using CareerPilot.Services.Documents;
using CareerPilot.Services.IndividualProfiles;
using CareerPilot.Services.InterviewPractices;
using CareerPilot.Services.JobApplications;
using CareerPilot.Services.JobMatches;
using CareerPilot.Services.Jobs;
using CareerPilot.Services.MyAccount;
using CareerPilot.Services.Notifications;
using CareerPilot.Services.ProfilePhotos;
using Volo.Abp.Content;
using Volo.Abp.Timing;

namespace CareerPilot;

public abstract class CareerPilotApplicationTestBase : CareerPilotTestBase<CareerPilotApplicationTestModule>
{
    protected IAiTaskAppService AiTaskAppService => GetRequiredService<IAiTaskAppService>();
    protected IResumeDocumentAppService ResumeDocumentAppService => GetRequiredService<IResumeDocumentAppService>();
    protected IResumeParseAppService ResumeParseAppService => GetRequiredService<IResumeParseAppService>();
    protected IIndividualProfileAppService IndividualProfileAppService => GetRequiredService<IIndividualProfileAppService>();
    protected IJobAppService JobAppService => GetRequiredService<IJobAppService>();
    protected IJobApplicationAppService JobApplicationAppService => GetRequiredService<IJobApplicationAppService>();
    protected IMyAccountAppService MyAccountAppService => GetRequiredService<IMyAccountAppService>();
    protected IJobRequirementExtractionAppService JobRequirementExtractionAppService => GetRequiredService<IJobRequirementExtractionAppService>();
    protected IJobMatchAppService JobMatchAppService => GetRequiredService<IJobMatchAppService>();
    protected ICareerNoteAppService CareerNoteAppService => GetRequiredService<ICareerNoteAppService>();
    protected ICareerAssistantAppService CareerAssistantAppService => GetRequiredService<ICareerAssistantAppService>();
    protected IInterviewPracticeAppService InterviewPracticeAppService => GetRequiredService<IInterviewPracticeAppService>();
    protected IIndividualDashboardAppService IndividualDashboardAppService => GetRequiredService<IIndividualDashboardAppService>();
    protected IMyPhotoAppService MyPhotoAppService => GetRequiredService<IMyPhotoAppService>();
    protected ICompanyPhotoAppService CompanyPhotoAppService => GetRequiredService<ICompanyPhotoAppService>();
    protected IPhotoAppService PhotoAppService => GetRequiredService<IPhotoAppService>();

    protected AiTaskProcessor AiTaskProcessor => GetRequiredService<AiTaskProcessor>();
    protected ResumeParseProcessor ResumeParseProcessor => GetRequiredService<ResumeParseProcessor>();
    protected INotificationAppService NotificationAppService => GetRequiredService<INotificationAppService>();
    protected JobMatchProcessor JobMatchProcessor => GetRequiredService<JobMatchProcessor>();

    protected FakeChatCompletionProvider ChatCompletionProvider => GetRequiredService<FakeChatCompletionProvider>();
    protected FakeResumeParsingProvider ResumeParsingProvider => GetRequiredService<FakeResumeParsingProvider>();
    protected FakeJobRequirementExtractionProvider JobRequirementExtractionProvider => GetRequiredService<FakeJobRequirementExtractionProvider>();
    protected FakeEmbeddingProvider EmbeddingProvider => GetRequiredService<FakeEmbeddingProvider>();
    protected FakeCareerAssistantProvider CareerAssistantProvider => GetRequiredService<FakeCareerAssistantProvider>();
    protected FakeInterviewCoachProvider InterviewCoachProvider => GetRequiredService<FakeInterviewCoachProvider>();
    protected TestClock Clock => (TestClock)GetRequiredService<IClock>();

    /// <summary>Accepts the current version of every consent, as a user who finished onboarding has.</summary>
    protected async Task AcceptAllConsentsAsync()
    {
        foreach (var (type, version) in ConsentConstants.CurrentVersions)
        {
            await MyAccountAppService.AcceptConsentAsync(new ConsentAcceptDto(type, version));
        }
    }

    /// <summary>Uploads the fake resume, parses and approves it.</summary>
    protected async Task<ResumeDocumentDto> UploadApprovedResumeAsync()
    {
        var document = await UploadResumeAsync();
        var parse = await ResumeParseAppService.CreateAsync(document.Id);
        await ResumeParseProcessor.ProcessNextAsync();
        await ResumeParseAppService.ApproveAsync(parse.Id, new ResumeParseApproveDto());
        return document;
    }

    protected async Task<ResumeDocumentDto> UploadResumeAsync(string fileName = "cv.pdf", byte[]? content = null)
    {
        await AcceptAllConsentsAsync();

        var upload = new ResumeDocumentUploadDto
        {
            File = File(fileName, ResumeDocumentConstants.GenericBinaryContentType, content ?? TestDocuments.Pdf)
        };

        return await ResumeDocumentAppService.UploadAsync(upload);
    }

    protected static IRemoteStreamContent File(string fileName, string contentType, byte[] content)
    {
        return new RemoteStreamContent(new MemoryStream(content), fileName, contentType);
    }
}
