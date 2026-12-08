using System;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp;
using Volo.Abp.Guids;
using Shouldly;
using Xunit;

namespace CareerPilot.IndividualProfiles;

public class IndividualProfileTests
{
    [Fact]
    public void Resume_data_fills_only_empty_fields()
    {
        var profile = new IndividualProfile(Guid.NewGuid(), Guid.NewGuid(), "Ayşe", "Yılmaz");
        profile.Update("Ayşe", "Yılmaz", "Backend Developer", null, null, null);

        var applied = profile.ApplyResumeDataIfMissing("Frontend Developer", " İstanbul ", "  ");

        applied.ShouldBe([IndividualProfileConstants.AppliedFields.Location]);
        profile.Headline.ShouldBe("Backend Developer");
        profile.Location.ShouldBe("İstanbul");
        profile.Summary.ShouldBeNull();
    }

    [Fact]
    public void Values_that_do_not_fit_are_skipped_instead_of_truncated()
    {
        var profile = new IndividualProfile(Guid.NewGuid(), Guid.NewGuid(), "Ayşe", "Yılmaz");

        var applied = profile.ApplyResumeDataIfMissing(new string('x', IndividualProfileConstants.HeadlineMaxLength + 1), null, null);

        applied.ShouldBeEmpty();
        profile.Headline.ShouldBeNull();
    }

    [Fact]
    public void Merging_adds_only_entries_the_profile_does_not_have()
    {
        var profile = new IndividualProfile(Guid.NewGuid(), Guid.NewGuid(), "Ayşe", "Yılmaz");
        profile.ReplaceDetails(SimpleGuidGenerator.Instance, new ProfileDetailsData(
            [new ProfileExperienceData("Acme", "Backend Developer", "2020-01", null, true, "Kendi notum")],
            [],
            ["C#"],
            [new ProfileLanguageData("İngilizce", "C1")],
            []));

        var applied = profile.MergeDetails(SimpleGuidGenerator.Instance, new ProfileDetailsData(
            [
                new ProfileExperienceData(" acme ", "BACKEND DEVELOPER", "2020-01", null, true, "CV açıklaması"),
                new ProfileExperienceData("Globex", "Developer", "2018-01", "2019-12", false, null)
            ],
            [new ProfileEducationData("ODTÜ", "Lisans", null, "2014", "2018")],
            ["c#", "PostgreSQL", "PostgreSQL"],
            [new ProfileLanguageData("ingilizce", "B2")],
            []));

        applied.ShouldBe([
            IndividualProfileConstants.AppliedFields.Experiences,
            IndividualProfileConstants.AppliedFields.Education,
            IndividualProfileConstants.AppliedFields.Skills
        ]);
        profile.Experiences.Count.ShouldBe(2);
        profile.Experiences.ShouldContain(e => e.Company == "Acme" && e.Description == "Kendi notum");
        profile.Skills.Select(s => s.Name).ShouldBe(["C#", "PostgreSQL"]);
        profile.Languages.Single().Level.ShouldBe("C1");
    }

    [Fact]
    public void Replacing_details_over_a_section_limit_is_refused()
    {
        var profile = new IndividualProfile(Guid.NewGuid(), Guid.NewGuid(), "Ayşe", "Yılmaz");
        var skills = Enumerable.Range(0, IndividualProfileConstants.MaxSkillCount + 1).Select(i => $"Skill {i}").ToList();

        Should.Throw<BusinessException>(() => profile.ReplaceDetails(SimpleGuidGenerator.Instance, ProfileDetailsData.Empty with { Skills = skills }))
            .Code.ShouldBe(ExceptionCodes.IndividualProfile.InvalidDetails);
    }

    [Fact]
    public void A_current_position_never_keeps_an_end_date()
    {
        var profile = new IndividualProfile(Guid.NewGuid(), Guid.NewGuid(), "Ayşe", "Yılmaz");
        profile.MergeDetails(SimpleGuidGenerator.Instance, ProfileDetailsData.Empty with
        {
            Experiences = [new ProfileExperienceData("Acme", "Developer", "2020", "2021", true, null)]
        });

        profile.Experiences.Single().EndDate.ShouldBeNull();
    }
}
