using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CareerPilot.Dtos.Documents;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Matching;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Models.Matching;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.JobMatches;

public class JobMatchMapper : ITransientDependency
{
    /// <summary>
    /// The resume as the match may see it. Name, location, summary and headline of the parse are dropped here:
    /// personal attributes never reach the scoring. Job preferences come from the user's profile.
    /// </summary>
    public MatchCandidate ToCandidate(ParsedResumeDto resume, IndividualProfile? profile)
    {
        return new MatchCandidate(
            resume.Skills.Select(s => new MatchCandidateSkill(s.Name, s.Evidence)).ToList(),
            resume.Experiences
                .Select(e => new MatchCandidateExperience(e.Title, e.Company, e.StartDate, e.EndDate, e.IsCurrent, e.Description, e.Skills))
                .ToList(),
            resume.Education.Select(e => new MatchCandidateEducation(e.Degree, e.Field, e.Institution)).ToList(),
            resume.Languages.Select(l => new MatchCandidateLanguage(l.Name, l.Level)).ToList(),
            resume.Certifications,
            profile is null
                ? MatchCandidatePreferences.None
                : new MatchCandidatePreferences(
                    JsonListSerializer.Deserialize<string>(profile.PreferredLocationsJson),
                    JsonListSerializer.Deserialize<JobWorkMode>(profile.WorkModesJson),
                    JsonListSerializer.Deserialize<EmploymentType>(profile.EmploymentTypesJson))
        );
    }

    public MatchJob ToMatchJob(Job job)
    {
        return new MatchJob(
            job.Title,
            JsonListSerializer.Deserialize<string>(job.RequiredSkillsJson),
            JsonListSerializer.Deserialize<string>(job.PreferredSkillsJson),
            JsonListSerializer.Deserialize<string>(job.LanguageRequirementsJson),
            job.MinimumExperienceYears,
            job.Location,
            job.WorkMode,
            job.EmploymentType
        );
    }

    public string SerializeInput(JobMatchInput input) => JsonSerializer.Serialize(input, JsonSerializerOptionsProvider.Web);

    public JobMatchInput? DeserializeInput(string json) => Deserialize<JobMatchInput>(json);

    /// <summary>
    /// Whether the match compared the same candidate with the same requirements. The reference date is left out:
    /// a match does not go stale only because time passed.
    /// </summary>
    public bool HasSameInput(JobMatch match, JobMatchInput input)
    {
        var stored = DeserializeInput(match.InputJson);
        return stored is not null
               && SerializeInput(stored with { ReferenceDate = default }) == SerializeInput(input with { ReferenceDate = default });
    }

    public string SerializeReport(JobMatchReport report) => JsonSerializer.Serialize(report, JsonSerializerOptionsProvider.Web);

    public JobMatchDto ToDto(JobMatch match)
    {
        var report = match.Status == JobMatchStatus.Completed ? Deserialize<JobMatchReport>(match.ResultJson) : null;
        return new JobMatchDto(
            match.Id,
            match.JobId,
            match.ResumeDocumentId,
            match.ResumeParseId,
            match.Status,
            match.OverallScore,
            match.ScoringVersion,
            match.EmbeddingModel,
            match.SemanticMatchingUsed,
            report is null ? null : ToReportDto(report),
            match.FailureCode,
            match.AttemptCount,
            match.CreationTime,
            match.CompletedAt
        );
    }

    public JobMatchReportDto ToReportDto(JobMatchReport report)
    {
        var skills = report.Requirements
            .Where(r => r.Criterion is MatchCriterion.RequiredSkill or MatchCriterion.PreferredSkill)
            .ToList();

        return new JobMatchReportDto(
            report.OverallScore,
            report.Coverage,
            report.ScoringVersion,
            report.SemanticMatchingUsed,
            Names(skills, MatchOutcome.Matched),
            Names(skills, MatchOutcome.Semantic),
            Names(skills, MatchOutcome.Related),
            Names(skills, MatchOutcome.Missing),
            report.Requirements.Where(r => r.Outcome == MatchOutcome.Unknown).Select(r => r.Requirement).ToList(),
            report.Requirements.Select(r => new RequirementMatchDto(
                r.Criterion, r.Requirement, r.Outcome, r.Explanation, r.CandidateValue, r.Evidence, r.EvidenceSource,
                r.EvidenceLabel, r.Confidence, r.Weight, r.Credit)).ToList(),
            new MatchScoringSettingsDto(
                report.Settings.RequiredSkillWeight,
                report.Settings.PreferredSkillWeight,
                report.Settings.LanguageWeight,
                report.Settings.ExperienceWeight,
                report.Settings.PreferenceWeight,
                report.Settings.SemanticCredit,
                report.Settings.RelatedCredit,
                report.Settings.LanguageLevelBelowCredit,
                report.Settings.SemanticThreshold)
        );
    }

    private static IReadOnlyList<string> Names(IEnumerable<RequirementMatch> requirements, MatchOutcome outcome)
    {
        return requirements.Where(r => r.Outcome == outcome).Select(r => r.Requirement).ToList();
    }

    private static T? Deserialize<T>(string? json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonSerializerOptionsProvider.Web);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
