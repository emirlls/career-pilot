using System;
using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using Shouldly;
using Xunit;

namespace CareerPilot.IndividualProfiles;

public class IndividualProfileTests
{
    [Fact]
    public void Resume_data_fills_only_empty_fields()
    {
        var profile = new IndividualProfile(Guid.NewGuid(), Guid.NewGuid(), "Ayşe", "Yılmaz");
        profile.Update("Ayşe", "Yılmaz", "Backend Developer", null, null, null, null);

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
}
