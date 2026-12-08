using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CareerPilot.Enums;
using CareerPilot.Models.Matching;
using Microsoft.Extensions.Options;
using Shouldly;
using Xunit;
using Xunit.Abstractions;

namespace CareerPilot.Matching;

/// <summary>
/// A small, synthetic, labelled set of requirement/resume pairs (<c>Data/skill_match_cases.json</c>) for the
/// rule-based part of matching. It guards against regressions of the catalog and the term search; it is not a
/// quality measurement on real resumes. Semantic similarity is evaluated separately in <c>ai/eval</c>.
/// </summary>
public class SkillMatchEvaluationTests
{
    private static readonly string[] Labels = ["match", "related", "missing"];

    private readonly ITestOutputHelper _output;

    public SkillMatchEvaluationTests(ITestOutputHelper output)
    {
        _output = output;
    }

    private sealed record Case(string Requirement, string[] Skills, string? Text, string Label);

    [Fact]
    public void Rule_based_matching_reaches_the_expected_precision_and_recall()
    {
        var cases = Load();
        cases.Count.ShouldBeGreaterThanOrEqualTo(20);
        Labels.ShouldAllBe(label => cases.Any(c => c.Label == label));

        var calculator = new JobMatchCalculator(Options.Create(new JobMatchScoringOptions()));
        var predictions = cases.Select(c => (Case: c, Predicted: Predict(calculator, c))).ToList();

        foreach (var label in Labels)
        {
            var truePositives = predictions.Count(p => p.Predicted == label && p.Case.Label == label);
            var predicted = predictions.Count(p => p.Predicted == label);
            var actual = predictions.Count(p => p.Case.Label == label);
            var precision = predicted == 0 ? 0 : (double)truePositives / predicted;
            var recall = (double)truePositives / actual;
            _output.WriteLine($"{label}: precision {precision:0.00}, recall {recall:0.00} ({actual} cases)");

            // A wrong "match" is the costly error: it hides a gap from the user.
            if (label == "match")
            {
                precision.ShouldBe(1, $"false matches: {Describe(predictions, label)}");
            }

            recall.ShouldBeGreaterThanOrEqualTo(0.9, $"{label} misses: {Describe(predictions, label)}");
        }
    }

    private static string Predict(JobMatchCalculator calculator, Case evaluationCase)
    {
        var candidate = new MatchCandidate(
            evaluationCase.Skills.Select(s => new MatchCandidateSkill(s, null)).ToList(),
            evaluationCase.Text is null
                ? []
                : [new MatchCandidateExperience("Developer", null, null, null, false, evaluationCase.Text, [])],
            [],
            [],
            [],
            MatchCandidatePreferences.None);
        var job = new MatchJob("Developer", [evaluationCase.Requirement], [], [], null, null, JobWorkMode.OnSite, EmploymentType.FullTime);

        var report = calculator.Calculate(
            new JobMatchInput(candidate, job, new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)),
            MatchPassageBuilder.Build(candidate),
            null);

        return report.Requirements.Single(r => r.Criterion == MatchCriterion.RequiredSkill).Outcome switch
        {
            MatchOutcome.Matched => "match",
            MatchOutcome.Related => "related",
            MatchOutcome.Missing => "missing",
            var other => other.ToString()
        };
    }

    private static string Describe(IEnumerable<(Case Case, string Predicted)> predictions, string label)
    {
        return string.Join("; ", predictions
            .Where(p => p.Case.Label != p.Predicted && (p.Case.Label == label || p.Predicted == label))
            .Select(p => $"{p.Case.Requirement} [{string.Join(",", p.Case.Skills)}] {p.Case.Label}→{p.Predicted}"));
    }

    private static List<Case> Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Matching", "Data", "skill_match_cases.json");
        return JsonSerializer.Deserialize<List<Case>>(File.ReadAllText(path), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }
}
