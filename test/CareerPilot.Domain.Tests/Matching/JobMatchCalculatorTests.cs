using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Models.Matching;
using Microsoft.Extensions.Options;
using Shouldly;
using Xunit;

namespace CareerPilot.Matching;

public class JobMatchCalculatorTests
{
    private static readonly DateTime ReferenceDate = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    private static readonly MatchCandidate Candidate = new(
        [new MatchCandidateSkill("C#", "5 yıl C# ile API geliştirdim"), new MatchCandidateSkill("MySQL", null)],
        [
            new MatchCandidateExperience("Backend Developer", "Acme", "2020-01", null, true,
                "ASP.NET Core ile REST servisleri yazdım.\nKonteyner tabanlı dağıtım süreçlerini yönettim.", ["Docker"])
        ],
        [],
        [new MatchCandidateLanguage("İngilizce", "B1")],
        [],
        new MatchCandidatePreferences(["İstanbul"], [JobWorkMode.Hybrid], [])
    );

    private static MatchJob Job(
        IReadOnlyList<string>? required = null,
        IReadOnlyList<string>? preferred = null,
        IReadOnlyList<string>? languages = null,
        int? minimumYears = null
    ) => new(
        "Backend Developer",
        required ?? [],
        preferred ?? [],
        languages ?? [],
        minimumYears,
        "İstanbul",
        JobWorkMode.Hybrid,
        EmploymentType.FullTime
    );

    private static JobMatchCalculator Calculator(JobMatchScoringOptions? options = null) =>
        new(Options.Create(options ?? new JobMatchScoringOptions()));

    private static JobMatchReport Calculate(
        MatchJob job,
        MatchCandidate? candidate = null,
        IReadOnlyDictionary<string, SemanticHit>? hits = null,
        JobMatchScoringOptions? options = null
    )
    {
        candidate ??= Candidate;
        return Calculator(options).Calculate(new JobMatchInput(candidate, job, ReferenceDate), MatchPassageBuilder.Build(candidate), hits);
    }

    private static RequirementMatch Requirement(JobMatchReport report, string requirement) =>
        report.Requirements.Single(r => r.Requirement == requirement);

    [Fact]
    public void Every_skill_outcome_is_explained_with_its_evidence()
    {
        var job = Job(required: ["csharp", ".NET", "Kubernetes", "Rust"], preferred: ["PostgreSQL"]);

        var report = Calculate(job);

        var listed = Requirement(report, "csharp");
        listed.Outcome.ShouldBe(MatchOutcome.Matched);
        listed.Explanation.ShouldBe(MatchExplanationCodes.SkillListed);
        listed.CandidateValue.ShouldBe("C#");
        listed.Evidence.ShouldBe("5 yıl C# ile API geliştirdim");
        listed.Credit.ShouldBe(1);

        // ASP.NET Core is mentioned in a passage and implies .NET.
        var mentioned = Requirement(report, ".NET");
        mentioned.Outcome.ShouldBe(MatchOutcome.Matched);
        mentioned.Explanation.ShouldBe(MatchExplanationCodes.MentionedInResume);
        mentioned.EvidenceSource.ShouldBe(MatchEvidenceSource.Experience);
        mentioned.EvidenceLabel.ShouldBe("Backend Developer — Acme");

        var related = Requirement(report, "Kubernetes");
        related.Outcome.ShouldBe(MatchOutcome.Related);
        related.CandidateValue.ShouldBe("Docker");
        related.Credit.ShouldBe(JobMatchConstants.DefaultRelatedCredit);

        var missing = Requirement(report, "Rust");
        missing.Outcome.ShouldBe(MatchOutcome.Missing);
        missing.Credit.ShouldBe(0);
        missing.Weight.ShouldBe(JobMatchConstants.DefaultRequiredSkillWeight);

        var preferred = Requirement(report, "PostgreSQL");
        preferred.Criterion.ShouldBe(MatchCriterion.PreferredSkill);
        preferred.Outcome.ShouldBe(MatchOutcome.Related);
        preferred.CandidateValue.ShouldBe("MySQL");

        report.SemanticMatchingUsed.ShouldBeFalse();
    }

    [Fact]
    public void The_score_is_the_weighted_share_of_evaluated_requirements()
    {
        // Required: C# 3×1, Rust 3×0; preferred Kubernetes 1×0.25; preferences weigh 0 by default.
        var report = Calculate(Job(required: ["C#", "Rust"], preferred: ["Kubernetes"]));

        report.OverallScore.ShouldBe((int)Math.Round(100 * (3 + 0.25) / 7, MidpointRounding.AwayFromZero));
        report.Coverage.ShouldBe(1);
        report.ScoringVersion.ShouldBe(JobMatchConstants.ScoringVersion);
        report.Settings.ShouldBe(new JobMatchScoringOptions().ToSettings());
    }

    [Fact]
    public void A_semantic_hit_counts_only_above_the_threshold()
    {
        var passage = MatchPassageBuilder.Build(Candidate).First(p => p.Text.Contains("Konteyner"));
        var job = Job(required: ["Container orchestration", "Serverless"]);
        var hits = new Dictionary<string, SemanticHit>
        {
            ["Container orchestration"] = new(passage, 0.82),
            ["Serverless"] = new(passage, 0.60)
        };

        var report = Calculate(job, hits: hits);

        var semantic = Requirement(report, "Container orchestration");
        semantic.Outcome.ShouldBe(MatchOutcome.Semantic);
        semantic.Confidence.ShouldBe(0.82);
        semantic.Evidence.ShouldBe(passage.Text);
        semantic.Credit.ShouldBe(JobMatchConstants.DefaultSemanticCredit);
        Requirement(report, "Serverless").Outcome.ShouldBe(MatchOutcome.Missing);
        report.SemanticMatchingUsed.ShouldBeTrue();

        var stricter = Calculate(job, hits: hits, options: new JobMatchScoringOptions { SemanticThreshold = 0.9 });
        Requirement(stricter, "Container orchestration").Outcome.ShouldBe(MatchOutcome.Missing);
        stricter.Settings.SemanticThreshold.ShouldBe(0.9);
    }

    [Fact]
    public void Missing_information_is_unknown_and_left_out_of_the_score()
    {
        var empty = new MatchCandidate([], [new MatchCandidateExperience("Developer", null, null, null, false, null, [])], [], [], [],
            MatchCandidatePreferences.None);
        var noSkills = new MatchCandidate([], [], [], [], [], MatchCandidatePreferences.None);

        var report = Calculate(Job(required: ["C#"], languages: ["İngilizce B2"], minimumYears: 3), noSkills);

        report.Requirements.ShouldAllBe(r => r.Outcome == MatchOutcome.Unknown && r.Weight == 0);
        Requirement(report, "C#").Explanation.ShouldBe(MatchExplanationCodes.ResumeHasNoSkillData);
        Requirement(report, "İngilizce B2").Explanation.ShouldBe(MatchExplanationCodes.ResumeHasNoLanguages);
        Requirement(report, "3").Explanation.ShouldBe(MatchExplanationCodes.ExperienceDatesIncomplete);
        Requirement(report, nameof(JobWorkMode.Hybrid)).Explanation.ShouldBe(MatchExplanationCodes.PreferenceNotSet);
        report.OverallScore.ShouldBeNull();
        report.Coverage.ShouldBe(0);

        var undated = Calculate(Job(minimumYears: 3), empty);
        Requirement(undated, "3").Outcome.ShouldBe(MatchOutcome.Unknown);
    }

    [Fact]
    public void Languages_compare_cefr_levels()
    {
        var report = Calculate(Job(languages: ["İngilizce B2", "English A2", "Almanca"]));

        var below = Requirement(report, "İngilizce B2");
        below.Outcome.ShouldBe(MatchOutcome.NotMet);
        below.Explanation.ShouldBe(MatchExplanationCodes.LanguageLevelBelow);
        below.CandidateValue.ShouldBe("İngilizce (B1)");
        below.Credit.ShouldBe(JobMatchConstants.DefaultLanguageLevelBelowCredit);

        Requirement(report, "English A2").Outcome.ShouldBe(MatchOutcome.Matched);
        Requirement(report, "Almanca").Outcome.ShouldBe(MatchOutcome.Missing);
    }

    [Fact]
    public void Experience_years_are_met_or_not_met_only_when_every_position_is_dated()
    {
        var report = Calculate(Job(minimumYears: 5));
        Requirement(report, "5").Outcome.ShouldBe(MatchOutcome.Matched);
        Requirement(report, "5").CandidateValue.ShouldBe("7");

        var tooFew = Calculate(Job(minimumYears: 10));
        Requirement(tooFew, "10").Outcome.ShouldBe(MatchOutcome.NotMet);
        Requirement(tooFew, "10").Explanation.ShouldBe(MatchExplanationCodes.ExperienceYearsBelow);
    }

    [Fact]
    public void Preferences_are_shown_and_only_scored_when_weighted()
    {
        var report = Calculate(Job(required: ["C#"]));

        Requirement(report, nameof(JobWorkMode.Hybrid)).Outcome.ShouldBe(MatchOutcome.Matched);
        Requirement(report, nameof(JobWorkMode.Hybrid)).Weight.ShouldBe(0);
        Requirement(report, "İstanbul").Outcome.ShouldBe(MatchOutcome.Matched);
        Requirement(report, nameof(EmploymentType.FullTime)).Outcome.ShouldBe(MatchOutcome.Unknown);
        report.OverallScore.ShouldBe(100);

        var remote = Calculate(Job(required: ["C#"]) with { WorkMode = JobWorkMode.Remote, Location = "Ankara" },
            options: new JobMatchScoringOptions { PreferenceWeight = 1 });
        Requirement(remote, nameof(JobWorkMode.Remote)).Outcome.ShouldBe(MatchOutcome.NotMet);
        Requirement(remote, "Ankara").Explanation.ShouldBe(MatchExplanationCodes.RemoteJob);
        remote.OverallScore.ShouldBe((int)Math.Round(100 * 4d / 5, MidpointRounding.AwayFromZero));
    }

    [Fact]
    public void Duplicate_requirements_are_evaluated_once_and_required_wins()
    {
        var report = Calculate(Job(required: ["C#", "csharp"], preferred: ["C#", "Docker"]));

        report.Requirements.Count(r => r.Criterion is MatchCriterion.RequiredSkill or MatchCriterion.PreferredSkill).ShouldBe(2);
        Requirement(report, "Docker").Criterion.ShouldBe(MatchCriterion.PreferredSkill);
    }

    [Fact]
    public void The_same_input_gives_the_same_report()
    {
        var job = Job(required: ["C#", "Kubernetes", "Rust"], languages: ["İngilizce B2"], minimumYears: 3);

        var first = Calculate(job);
        var second = Calculate(job);

        second.OverallScore.ShouldBe(first.OverallScore);
        second.Requirements.ShouldBe(first.Requirements);
    }

    [Fact]
    public void Contact_details_in_skill_evidence_are_masked()
    {
        var candidate = Candidate with { Skills = [new MatchCandidateSkill("C#", "Referans: ali@example.com")] };

        var report = Calculate(Job(required: ["C#"]), candidate);

        Requirement(report, "C#").Evidence.ShouldBe($"Referans: {PersonalDataMasker.EmailPlaceholder}");
    }

    [Theory]
    [InlineData(typeof(MatchCandidate))]
    [InlineData(typeof(MatchCandidateExperience))]
    [InlineData(typeof(MatchCandidateEducation))]
    [InlineData(typeof(MatchCandidateSkill))]
    [InlineData(typeof(MatchCandidateLanguage))]
    [InlineData(typeof(MatchCandidatePreferences))]
    [InlineData(typeof(MatchJob))]
    public void Matching_inputs_carry_no_sensitive_or_identifying_attributes(Type type)
    {
        string[] forbidden =
        [
            "name", "surname", "email", "phone", "birth", "age", "gender", "sex", "nationality", "religion", "marital",
            "photo", "address", "headline", "summary", "disability", "health", "maximumexperience"
        ];

        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name.ToLowerInvariant())
            .Where(p => p != "name" || type == typeof(MatchCandidate));

        // A skill or language "Name" is the skill itself, not a person's name.
        foreach (var property in properties)
        {
            forbidden.ShouldNotContain(f => property == f || (f.Length > 4 && property.Contains(f)), $"{type.Name}.{property}");
        }

        typeof(MatchCandidate).GetProperties().Select(p => p.Name)
            .ShouldBe([
                nameof(MatchCandidate.Skills), nameof(MatchCandidate.Experiences), nameof(MatchCandidate.Education),
                nameof(MatchCandidate.Languages), nameof(MatchCandidate.Certifications), nameof(MatchCandidate.Preferences)
            ], ignoreOrder: true);
    }
}
