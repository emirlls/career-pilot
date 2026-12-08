using System;
using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Talent;

public class CandidateTests
{
    private static Candidate Create(params string[] tags) =>
        new(Guid.NewGuid(), Guid.NewGuid(), " Ayşe Yılmaz ", " ayse@example.com ", null, null, null, CandidateSource.Referral, null, tags);

    [Fact]
    public void Tags_are_trimmed_merged_case_insensitively_and_stored_unescaped()
    {
        var candidate = Create(" Backend ", "backend", "Şirket içi", " ");

        candidate.FullName.ShouldBe("Ayşe Yılmaz");
        candidate.Email.ShouldBe("ayse@example.com");
        candidate.GetTags().ShouldBe(["Backend", "Şirket içi"]);
        candidate.TagsJson.ShouldContain("Şirket içi");
    }

    [Fact]
    public void Invalid_names_emails_and_tag_lists_are_rejected()
    {
        Should.Throw<BusinessException>(() => new Candidate(
                Guid.NewGuid(), Guid.NewGuid(), " ", null, null, null, null, CandidateSource.Other, null, null))
            .Code.ShouldBe(ExceptionCodes.Candidate.InvalidInput);
        Should.Throw<BusinessException>(() => new Candidate(
                Guid.NewGuid(), Guid.NewGuid(), "Ayşe", "no-at-sign", null, null, null, CandidateSource.Other, null, null))
            .Code.ShouldBe(ExceptionCodes.Candidate.InvalidInput);
        Should.Throw<BusinessException>(() => Create(new string('x', TalentConstants.TagMaxLength + 1)))
            .Code.ShouldBe(ExceptionCodes.Candidate.InvalidInput);
    }

    [Fact]
    public void A_candidate_always_belongs_to_a_company()
    {
        Should.Throw<ArgumentException>(() => new Candidate(
            Guid.NewGuid(), Guid.Empty, "Ayşe", null, null, null, null, CandidateSource.Other, null, null));
    }

    [Fact]
    public void An_archived_candidate_takes_nothing_new_until_restored()
    {
        var candidate = Create();

        candidate.Archive();
        candidate.Status.ShouldBe(CandidateStatus.Archived);
        Should.Throw<BusinessException>(candidate.EnsureActive).Code.ShouldBe(ExceptionCodes.Candidate.Archived);
        Should.Throw<BusinessException>(candidate.Archive).Code.ShouldBe(ExceptionCodes.Candidate.Archived);

        candidate.Restore();
        candidate.Status.ShouldBe(CandidateStatus.Active);
        Should.Throw<BusinessException>(candidate.Restore).Code.ShouldBe(ExceptionCodes.Candidate.InvalidInput);
    }
}
