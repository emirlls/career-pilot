using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Validation;
using Xunit;

namespace CareerPilot.IndividualProfiles;

public class IndividualProfileDetailsTests : CareerPilotApplicationTestBase
{
    private static readonly IndividualProfileDetailsUpdateDto Details = new(
        [new ProfileExperienceDto("Acme", ".NET Developer", "2021-03", null, true, "ABP ile modüler monolit")],
        [new ProfileEducationDto("İTÜ", "Lisans", "Bilgisayar Mühendisliği", "2015", "2019")],
        ["C#", "c#", "PostgreSQL"],
        [new ProfileLanguageDto("İngilizce", "B2")],
        [new ProfileCertificationDto("AZ-204", "Microsoft", "2023-05")],
        ["Backend Developer", " backend developer "],
        ["İstanbul"],
        [JobWorkMode.Remote, JobWorkMode.Hybrid, JobWorkMode.Remote],
        [EmploymentType.FullTime]
    );

    [Fact]
    public async Task Details_and_preferences_replace_the_stored_ones()
    {
        await IndividualProfileAppService.UpdateMineAsync(new IndividualProfileUpdateDto("Ayşe", "Yılmaz", null, null, null, null));

        var saved = await IndividualProfileAppService.UpdateMyDetailsAsync(Details);
        saved.Skills.ShouldBe(["C#", "PostgreSQL"]);
        saved.TargetPositions.ShouldBe(["Backend Developer"]);
        saved.WorkModes.ShouldBe([JobWorkMode.Remote, JobWorkMode.Hybrid]);
        saved.Certifications.ShouldHaveSingleItem().Issuer.ShouldBe("Microsoft");

        var replaced = await IndividualProfileAppService.UpdateMyDetailsAsync(Details with { Skills = ["Python"], Experiences = [] });
        replaced.Skills.ShouldBe(["Python"]);
        replaced.Experiences.ShouldBeEmpty();

        var reloaded = await IndividualProfileAppService.GetMineAsync();
        reloaded.Skills.ShouldBe(["Python"]);
        reloaded.Education.ShouldHaveSingleItem().Institution.ShouldBe("İTÜ");
        reloaded.EmploymentTypes.ShouldBe([EmploymentType.FullTime]);
    }

    [Fact]
    public async Task Details_need_an_existing_profile()
    {
        (await Should.ThrowAsync<BusinessException>(IndividualProfileAppService.UpdateMyDetailsAsync(Details)))
            .Code.ShouldBe(ExceptionCodes.IndividualProfile.NotFound);
    }

    [Fact]
    public async Task Invalid_details_are_rejected_at_the_input()
    {
        await Should.ThrowAsync<AbpValidationException>(IndividualProfileAppService.UpdateMyDetailsAsync(Details with
        {
            Experiences = [new ProfileExperienceDto("Acme", "Developer", "2022-01", "2021-01", false, null)]
        }));
        await Should.ThrowAsync<AbpValidationException>(IndividualProfileAppService.UpdateMyDetailsAsync(Details with
        {
            WorkModes = [(JobWorkMode)42]
        }));
    }
}
