using System;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Processors;
using CareerPilot.Repositories.Companies;
using CareerPilot.Security;
using CareerPilot.Services.Candidates;
using CareerPilot.Services.TalentPipeline;
using CareerPilot.Services.TalentSearch;
using Shouldly;
using Volo.Abp.MultiTenancy;
using Xunit;

namespace CareerPilot.Talent;

/// <summary>Two companies; Ayşe is a recruiter of company A, Mehmet joins where a test needs him.</summary>
public abstract class TalentTestBase : CareerPilotApplicationTestBase, IAsyncLifetime
{
    protected static readonly Guid CompanyA = Guid.Parse("c0000000-0000-0000-0000-00000000000a");
    protected static readonly Guid CompanyB = Guid.Parse("c0000000-0000-0000-0000-00000000000b");

    protected ICandidateAppService CandidateAppService => GetRequiredService<ICandidateAppService>();
    protected ICandidateResumeAppService CandidateResumeAppService => GetRequiredService<ICandidateResumeAppService>();
    protected ICandidateNoteAppService CandidateNoteAppService => GetRequiredService<ICandidateNoteAppService>();
    protected ITalentPipelineAppService TalentPipelineAppService => GetRequiredService<ITalentPipelineAppService>();
    protected ITalentSearchAppService TalentSearchAppService => GetRequiredService<ITalentSearchAppService>();
    protected CandidateResumeProcessor CandidateResumeProcessor => GetRequiredService<CandidateResumeProcessor>();
    protected CandidateIndexProcessor CandidateIndexProcessor => GetRequiredService<CandidateIndexProcessor>();

    public async Task InitializeAsync()
    {
        await JoinAsync(CompanyA, TestUsers.Ayse, CompanyRole.Recruiter);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    protected IDisposable InCompany(Guid tenantId) => GetRequiredService<ICurrentTenant>().Change(tenantId);

    protected async Task JoinAsync(Guid tenantId, TestUser user, CompanyRole role)
    {
        await WithUnitOfWorkAsync(() => GetRequiredService<ICompanyMembershipRepository>().InsertAsync(
            new CompanyMembership(Guid.NewGuid(), tenantId, user.Id, role, DateTime.UtcNow), autoSave: true));
    }

    protected async Task<CandidateDto> CreateCandidateAsync(string fullName = "Zeynep Kaya", params string[] tags)
    {
        return await CandidateAppService.CreateAsync(
            new CandidateSaveDto(fullName, "zeynep@example.com", null, "İzmir", "Backend Developer", CandidateSource.Referral, null, tags));
    }

    /// <summary>Uploads the fake resume for the candidate, analyses, approves and indexes it.</summary>
    protected async Task<CandidateResumeDto> AddIndexedResumeAsync(Guid candidateId)
    {
        var resume = await CandidateResumeAppService.UploadAsync(candidateId, new ResumeDocumentUploadDto
        {
            File = File("cv.pdf", ResumeDocumentConstants.GenericBinaryContentType, TestDocuments.Pdf)
        });
        (await CandidateResumeProcessor.ProcessNextAsync()).ShouldBeTrue();
        await CandidateResumeAppService.ApproveAsync(candidateId, resume.Id);
        (await CandidateIndexProcessor.ProcessNextAsync()).ShouldBeTrue();
        return await CandidateResumeAppService.GetAsync(candidateId, resume.Id);
    }
}
