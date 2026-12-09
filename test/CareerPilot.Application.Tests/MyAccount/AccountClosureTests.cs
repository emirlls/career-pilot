using System;
using System.Threading.Tasks;
using CareerPilot.Blobs;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Identity;
using CareerPilot.Repositories.Companies;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Validation;
using Xunit;

namespace CareerPilot.MyAccount;

public class AccountClosureTests : CareerPilotApplicationTestBase
{
    private FakeUserAccountService UserAccountService => GetRequiredService<FakeUserAccountService>();
    private InMemoryBlobProvider BlobProvider => GetRequiredService<InMemoryBlobProvider>();
    private ICompanyMembershipRepository MembershipRepository => GetRequiredService<ICompanyMembershipRepository>();

    [Fact]
    public async Task Deleting_personal_data_removes_every_personal_record_and_deactivates_the_account()
    {
        await IndividualProfileAppService.UpdateMineAsync(new IndividualProfileUpdateDto("Ayşe", "Yılmaz", null, null, null, null));
        var document = await UploadResumeAsync();
        await ResumeParseAppService.CreateAsync(document.Id);
        await ResumeParseProcessor.ProcessNextAsync();
        var job = await JobAppService.CreatePersonalAsync(new JobSaveDto("Dev", "Acme", "C#", null, null, null, null, null, null,
            JobWorkMode.Remote, EmploymentType.FullTime, null, null));
        await JobApplicationAppService.CreateAsync(new JobApplicationSaveDto(job.Id, job.Title, job.CompanyName, null, null, null, null, null));
        await AiTaskAppService.CreateChatAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, "Merhaba")], null));
        BlobProvider.Count.ShouldBeGreaterThan(0);

        var summary = await MyAccountAppService.DeletePersonalDataAsync(new PersonalDataDeletionRequestDto(MyAccountConstants.DeletionConfirmation));

        summary.ShouldBe(new PersonalDataDeletionDto(1, 0, true, 1, 1, 0, 0, 1, 2, false, 1));
        UserAccountService.Deactivated[TestUsers.Ayse.Id].ShouldBeTrue();
        BlobProvider.Count.ShouldBe(0);
        (await Should.ThrowAsync<BusinessException>(IndividualProfileAppService.GetMineAsync()))
            .Code.ShouldBe(ExceptionCodes.IndividualProfile.NotFound);
        (await JobAppService.GetPersonalListAsync(new JobListInput())).TotalCount.ShouldBe(0);
        (await JobApplicationAppService.GetListAsync(new JobApplicationListInput())).TotalCount.ShouldBe(0);
        (await AiTaskAppService.GetListAsync(new AiTaskListInput())).TotalCount.ShouldBe(0);
        (await MyAccountAppService.GetConsentsAsync()).ShouldAllBe(c => !c.IsGranted && c.AcceptedVersion == null);
    }

    [Fact]
    public async Task Deletion_needs_the_confirmation_text()
    {
        await Should.ThrowAsync<AbpValidationException>(
            MyAccountAppService.DeletePersonalDataAsync(new PersonalDataDeletionRequestDto("delete")));
        UserAccountService.Deactivated.ShouldNotContainKey(TestUsers.Ayse.Id);
    }

    [Fact]
    public async Task Deactivation_leaves_the_companies_but_keeps_the_data()
    {
        var tenantId = Guid.NewGuid();
        await WithUnitOfWorkAsync(() => MembershipRepository.InsertAsync(
            new CompanyMembership(Guid.NewGuid(), tenantId, TestUsers.Ayse.Id, CompanyRole.Recruiter, DateTime.UtcNow), autoSave: true));
        await IndividualProfileAppService.UpdateMineAsync(new IndividualProfileUpdateDto("Ayşe", "Yılmaz", null, null, null, null));

        await MyAccountAppService.DeactivateAsync();

        UserAccountService.Deactivated[TestUsers.Ayse.Id].ShouldBeFalse();
        (await MembershipRepository.GetActiveListByUserIdAcrossTenantsAsync(TestUsers.Ayse.Id)).ShouldBeEmpty();
        (await IndividualProfileAppService.GetMineAsync()).FirstName.ShouldBe("Ayşe");
    }

    [Fact]
    public async Task The_last_owner_of_a_company_cannot_close_the_account()
    {
        await WithUnitOfWorkAsync(() => MembershipRepository.InsertAsync(
            new CompanyMembership(Guid.NewGuid(), Guid.NewGuid(), TestUsers.Ayse.Id, CompanyRole.Owner, DateTime.UtcNow), autoSave: true));
        await IndividualProfileAppService.UpdateMineAsync(new IndividualProfileUpdateDto("Ayşe", "Yılmaz", null, null, null, null));

        (await Should.ThrowAsync<BusinessException>(
                MyAccountAppService.DeletePersonalDataAsync(new PersonalDataDeletionRequestDto(MyAccountConstants.DeletionConfirmation))))
            .Code.ShouldBe(ExceptionCodes.MyAccount.LastCompanyOwner);
        (await IndividualProfileAppService.GetMineAsync()).FirstName.ShouldBe("Ayşe");
        UserAccountService.Deactivated.ShouldNotContainKey(TestUsers.Ayse.Id);
    }
}
