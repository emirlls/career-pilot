using System.Linq;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.Documents;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Validation;
using Xunit;

namespace CareerPilot.MyAccount;

public class MyAccountTests : CareerPilotApplicationTestBase
{
    [Fact]
    public async Task Onboarding_lists_the_open_steps_until_each_is_done()
    {
        var initial = await MyAccountAppService.GetOnboardingAsync();
        initial.IsCompleted.ShouldBeFalse();
        initial.PendingSteps.ShouldBe([OnboardingConstants.Steps.PrivacyNotice, OnboardingConstants.Steps.Profile, OnboardingConstants.Steps.Resume]);

        await IndividualProfileAppService.UpdateMineAsync(new IndividualProfileUpdateDto("Ada", "Yılmaz", null, null, null, null));
        await UploadResumeAsync();

        var completed = await MyAccountAppService.GetOnboardingAsync();
        completed.PendingSteps.ShouldBeEmpty();
        completed.IsCompleted.ShouldBeTrue();
        completed.AiProcessingAccepted.ShouldBeTrue();
        completed.ResumeCount.ShouldBe(1);
    }

    [Fact]
    public async Task Consents_report_the_current_version_and_the_decision()
    {
        var consents = await MyAccountAppService.GetConsentsAsync();
        consents.Select(c => c.Type).ShouldBe([ConsentType.PrivacyNotice, ConsentType.AiProcessing]);
        consents.ShouldAllBe(c => !c.IsGranted && c.AcceptedVersion == null);

        var accepted = await MyAccountAppService.AcceptConsentAsync(new ConsentAcceptDto(ConsentType.AiProcessing, ConsentConstants.AiProcessingVersion));
        accepted.IsGranted.ShouldBeTrue();
        accepted.AcceptedVersion.ShouldBe(ConsentConstants.AiProcessingVersion);

        var withdrawn = await MyAccountAppService.WithdrawConsentAsync(ConsentType.AiProcessing);
        withdrawn.IsGranted.ShouldBeFalse();
        withdrawn.WithdrawnAt.ShouldNotBeNull();

        var again = await MyAccountAppService.AcceptConsentAsync(new ConsentAcceptDto(ConsentType.AiProcessing, ConsentConstants.AiProcessingVersion));
        again.IsGranted.ShouldBeTrue();
        again.WithdrawnAt.ShouldBeNull();
    }

    [Fact]
    public async Task An_outdated_version_is_not_accepted()
    {
        var exception = await Should.ThrowAsync<BusinessException>(
            MyAccountAppService.AcceptConsentAsync(new ConsentAcceptDto(ConsentType.PrivacyNotice, "2000-01-01")));
        exception.Code.ShouldBe(ExceptionCodes.Consent.OutdatedVersion);
    }

    [Fact]
    public async Task An_unknown_consent_type_is_rejected_by_validation()
    {
        await Should.ThrowAsync<AbpValidationException>(
            MyAccountAppService.AcceptConsentAsync(new ConsentAcceptDto((ConsentType)99, "v")));
    }

    [Fact]
    public async Task Resume_upload_needs_the_privacy_notice()
    {
        var upload = new ResumeDocumentUploadDto { File = File("cv.pdf", ResumeDocumentConstants.GenericBinaryContentType, TestDocuments.Pdf) };

        var exception = await Should.ThrowAsync<BusinessException>(ResumeDocumentAppService.UploadAsync(upload));
        exception.Code.ShouldBe(ExceptionCodes.Consent.Required);
    }

    [Fact]
    public async Task Ai_features_stop_once_ai_processing_consent_is_withdrawn()
    {
        var document = await UploadResumeAsync();
        await MyAccountAppService.WithdrawConsentAsync(ConsentType.AiProcessing);

        (await Should.ThrowAsync<BusinessException>(ResumeParseAppService.CreateAsync(document.Id)))
            .Code.ShouldBe(ExceptionCodes.Consent.Required);
        (await Should.ThrowAsync<BusinessException>(
                AiTaskAppService.CreateChatAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, "Merhaba")], null))))
            .Code.ShouldBe(ExceptionCodes.Consent.Required);
    }
}
