using System;
using System.Linq;
using CareerPilot.Enums;
using CareerPilot.Matching;
using CareerPilot.Models.Matching;
using Shouldly;
using Xunit;

namespace CareerPilot.Matching;

public class MatchingCatalogTests
{
    [Theory]
    [InlineData("csharp", "C#")]
    [InlineData("C#", "c sharp")]
    [InlineData("Postgres", "PostgreSQL")]
    [InlineData("PostgreSQL", "SQL")]
    [InlineData("ASP.NET Core", ".NET")]
    [InlineData("ABP", "ASP.NET Core")]
    [InlineData("K8s", "Kubernetes")]
    [InlineData("Rust", "rust")]
    public void A_skill_satisfies_itself_its_aliases_and_more_general_skills(string candidate, string required)
    {
        SkillCatalog.Satisfies(candidate, required).ShouldBeTrue();
    }

    [Theory]
    [InlineData("SQL", "PostgreSQL")]
    [InlineData(".NET", "ASP.NET Core")]
    [InlineData("Java", "JavaScript")]
    [InlineData("Docker", "Kubernetes")]
    public void A_general_or_different_skill_does_not_satisfy_a_specific_one(string candidate, string required)
    {
        SkillCatalog.Satisfies(candidate, required).ShouldBeFalse();
    }

    [Fact]
    public void Skills_of_one_family_are_related_but_not_equivalent()
    {
        SkillCatalog.AreRelated("Docker", "Kubernetes").ShouldBeTrue();
        SkillCatalog.AreRelated("MySQL", "PostgreSQL").ShouldBeTrue();
        SkillCatalog.AreRelated("PostgreSQL", "SQL").ShouldBeFalse();
        SkillCatalog.AreRelated("Docker", "React").ShouldBeFalse();
        SkillCatalog.AreRelated("Rust", "Go").ShouldBeFalse();
    }

    [Fact]
    public void Search_terms_include_more_specific_skills_and_leave_out_everyday_words()
    {
        SkillCatalog.GetSearchTerms("SQL").ShouldContain("postgresql");
        SkillCatalog.GetSearchTerms("SQL").ShouldContain("mssql");
        SkillCatalog.GetSearchTerms("Go").ShouldBe(["golang"]);
        SkillCatalog.GetSearchTerms("Rust").ShouldBe(["rust"]);
        SkillCatalog.GetSearchTerms("REST API").ShouldNotContain("rest");
        SkillCatalog.GetSearchTerms("REST API").ShouldContain("restful");
    }

    [Fact]
    public void Normalization_handles_turkish_letters_and_whitespace()
    {
        MatchText.Normalize("  İNGİLİZCE   Java ").ShouldBe(MatchText.Normalize("ingilizce java"));
        MatchText.Normalize("a \t b").ShouldBe(MatchText.Normalize("A B"));
        MatchText.Normalize(null).ShouldBe(string.Empty);
    }

    [Theory]
    [InlineData("java ve spring", "java", true)]
    [InlineData("javascript", "java", false)]
    [InlineData("asp.net core", ".net", false)]
    [InlineData("c# ve c++", "c", false)]
    [InlineData("docker'ı kullandım", "docker", true)]
    [InlineData("ci/cd hatları", "ci/cd", true)]
    public void Terms_are_matched_as_whole_terms(string text, string term, bool expected)
    {
        MatchText.ContainsTerm(text, term).ShouldBe(expected);
    }

    [Theory]
    [InlineData("İngilizce (B2)", "english", 4)]
    [InlineData("English - C1", "english", 5)]
    [InlineData("Almanca orta seviye", "german", 3)]
    [InlineData("Türkçe anadil", "turkish", 6)]
    public void Languages_and_levels_are_read_from_free_text(string text, string language, int level)
    {
        LanguageCatalog.FindLanguage(text).ShouldBe(language);
        LanguageCatalog.FindLevel(text).ShouldBe(level);
    }

    [Fact]
    public void A_text_without_a_language_or_level_gives_null()
    {
        LanguageCatalog.FindLanguage("Takım çalışması").ShouldBeNull();
        LanguageCatalog.FindLevel("İngilizce").ShouldBeNull();
        LanguageCatalog.FindLevel(null).ShouldBeNull();
    }

    [Fact]
    public void Overlapping_positions_count_once_and_current_positions_run_to_the_reference_date()
    {
        var total = ExperienceYears.Calculate(
        [
            Experience("2018-01", "2020-12"),
            Experience("2020-01", "2021-12"),
            Experience("2023-01", null, isCurrent: true)
        ], new DateTime(2024, 12, 15, 0, 0, 0, DateTimeKind.Utc));

        total.Years.ShouldBe(6);
        total.HasUndatedPositions.ShouldBeFalse();
        total.PositionCount.ShouldBe(3);
    }

    [Fact]
    public void A_bare_year_covers_the_whole_year_and_undated_positions_are_flagged()
    {
        var total = ExperienceYears.Calculate([Experience("2020", "2021"), Experience(null, "2022")],
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        total.Years.ShouldBe(2);
        total.HasUndatedPositions.ShouldBeTrue();
    }

    [Fact]
    public void Contact_details_are_masked()
    {
        var masked = PersonalDataMasker.Mask("Bana ali.veli@example.com, +90 (532) 123 45 67 veya https://example.com/ali ile ulaşın. 2019-2021");

        masked.ShouldNotContain("example.com");
        masked.ShouldNotContain("532");
        masked.ShouldContain(PersonalDataMasker.EmailPlaceholder);
        masked.ShouldContain(PersonalDataMasker.PhonePlaceholder);
        masked.ShouldContain(PersonalDataMasker.LinkPlaceholder);
        masked.ShouldContain("2019-2021");
    }

    [Fact]
    public void Passages_are_short_masked_labelled_and_unique()
    {
        var longDescription = string.Join("\n", new string('a', 500), new string('b', 500), "İletişim: ali@example.com");
        var candidate = new MatchCandidate(
            [],
            [
                new MatchCandidateExperience("Backend Developer", "Acme", "2020", null, true, longDescription, ["C#", "Docker"]),
                new MatchCandidateExperience("Backend Developer", "Acme", "2020", null, true, longDescription, ["C#", "Docker"])
            ],
            [new MatchCandidateEducation("Lisans", "Bilgisayar Mühendisliği", "ODTÜ")],
            [],
            ["AWS Certified Developer"],
            MatchCandidatePreferences.None);

        var passages = MatchPassageBuilder.Build(candidate);

        passages.ShouldAllBe(p => p.Text.Length <= Constants.JobMatchConstants.MaxPassageCharacters);
        passages.ShouldAllBe(p => !p.Text.Contains("example.com"));
        passages.ShouldAllBe(p => p.ContentHash == ContentHasher.Hash(p.Text));
        passages.Select(p => p.ContentHash).ShouldBeUnique();
        passages.ShouldContain(p => p.Source == MatchEvidenceSource.Experience && p.Label == "Backend Developer — Acme");
        passages.ShouldContain(p => p.Source == MatchEvidenceSource.Experience && p.Text.Contains("Beceriler: C#, Docker"));
        passages.ShouldContain(p => p.Source == MatchEvidenceSource.Education);
        passages.ShouldContain(p => p.Source == MatchEvidenceSource.Certification && p.Text == "AWS Certified Developer");
    }

    [Fact]
    public void Cosine_similarity_and_best_passage_are_deterministic()
    {
        SemanticSearch.Cosine([1, 0], [1, 0]).ShouldBe(1, 1e-9);
        SemanticSearch.Cosine([1, 0], [0, 1]).ShouldBe(0, 1e-9);
        SemanticSearch.Cosine([0, 0], [1, 0]).ShouldBe(0);
        SemanticSearch.Cosine([], []).ShouldBe(0);

        var first = new MatchPassage(ContentHasher.Hash("a"), "a", MatchEvidenceSource.Experience, null);
        var second = new MatchPassage(ContentHasher.Hash("b"), "b", MatchEvidenceSource.Experience, null);
        var best = SemanticSearch.FindBest([1, 0], [(first, [0.6f, 0.8f]), (second, [0.6f, 0.8f])]).ShouldNotBeNull();
        best.Passage.ShouldBe(first);
        best.Similarity.ShouldBe(0.6, 1e-6);
        SemanticSearch.FindBest([1, 0], []).ShouldBeNull();
    }

    [Fact]
    public void Scoring_options_are_clamped()
    {
        var settings = new JobMatchScoringOptions
        {
            RequiredSkillWeight = -5,
            PreferredSkillWeight = double.NaN,
            SemanticCredit = 3,
            SemanticThreshold = 0.8
        }.ToSettings();

        settings.RequiredSkillWeight.ShouldBe(Constants.JobMatchConstants.MinWeight);
        settings.PreferredSkillWeight.ShouldBe(Constants.JobMatchConstants.MinWeight);
        settings.SemanticCredit.ShouldBe(Constants.JobMatchConstants.MaxCredit);
        settings.SemanticThreshold.ShouldBe(0.8);
    }

    private static MatchCandidateExperience Experience(string? start, string? end, bool isCurrent = false) =>
        new("Developer", "Acme", start, end, isCurrent, null, []);
}
