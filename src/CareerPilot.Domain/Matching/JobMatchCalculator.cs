using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Models.Matching;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Matching;

/// <summary>
/// The hybrid, explainable comparison of a resume with a job. Every requirement is evaluated on its own, in this
/// order: listed or implied skill (catalog), whole-term mention in a resume passage, semantic similarity of a
/// passage (embeddings, when available), related skill of the same family. Missing information is reported as
/// unknown and left out of the score instead of counting against the candidate. The result is deterministic for
/// the same input, embeddings and settings.
/// </summary>
public class JobMatchCalculator : ITransientDependency
{
    private readonly JobMatchScoringOptions _options;

    public JobMatchCalculator(IOptions<JobMatchScoringOptions> options)
    {
        _options = options.Value;
    }

    /// <param name="semanticHits">
    /// The closest passage per requirement text (skills only); <c>null</c> when the embedding model was not available.
    /// </param>
    /// <param name="evaluatePreferences">
    /// <c>false</c> when the candidate's own job preferences are not known (company candidates): location, work mode
    /// and employment type are then not compared at all instead of being listed as unknown.
    /// </param>
    public JobMatchReport Calculate(
        JobMatchInput input,
        IReadOnlyList<MatchPassage> passages,
        IReadOnlyDictionary<string, SemanticHit>? semanticHits,
        bool evaluatePreferences = true
    )
    {
        var settings = _options.ToSettings();
        var context = new Context(input, passages, semanticHits, settings);
        var requirements = new List<(RequirementMatch Match, double ConfiguredWeight)>();

        var requiredKeys = new HashSet<string>();
        foreach (var skill in Distinct(input.Job.RequiredSkills))
        {
            requiredKeys.Add(SkillCatalog.GetKey(skill));
            requirements.Add((EvaluateSkill(context, skill, MatchCriterion.RequiredSkill, settings.RequiredSkillWeight), settings.RequiredSkillWeight));
        }

        foreach (var skill in Distinct(input.Job.PreferredSkills).Where(s => !requiredKeys.Contains(SkillCatalog.GetKey(s))))
        {
            requirements.Add((EvaluateSkill(context, skill, MatchCriterion.PreferredSkill, settings.PreferredSkillWeight), settings.PreferredSkillWeight));
        }

        foreach (var language in Distinct(input.Job.LanguageRequirements))
        {
            requirements.Add((EvaluateLanguage(context, language, settings.LanguageWeight), settings.LanguageWeight));
        }

        if (input.Job.MinimumExperienceYears is { } minimumYears and > 0)
        {
            requirements.Add((EvaluateExperience(input, minimumYears, settings.ExperienceWeight), settings.ExperienceWeight));
        }

        if (evaluatePreferences)
        {
            foreach (var preference in EvaluatePreferences(input.Job, input.Candidate.Preferences, settings.PreferenceWeight))
            {
                requirements.Add((preference, settings.PreferenceWeight));
            }
        }

        var totalWeight = requirements.Sum(r => r.ConfiguredWeight);
        var evaluatedWeight = requirements.Sum(r => r.Match.Weight);
        var earned = requirements.Sum(r => r.Match.Weight * r.Match.Credit);
        int? score = evaluatedWeight > 0
            ? (int)Math.Round(100 * earned / evaluatedWeight, MidpointRounding.AwayFromZero)
            : null;
        var coverage = totalWeight > 0 ? Math.Round(evaluatedWeight / totalWeight, JobMatchConstants.CreditDecimals) : 0;

        return new JobMatchReport(
            score,
            coverage,
            JobMatchConstants.ScoringVersion,
            semanticHits is not null,
            settings,
            requirements.Select(r => r.Match).ToList()
        );
    }

    private static RequirementMatch EvaluateSkill(Context context, string skill, MatchCriterion criterion, double weight)
    {
        var candidate = context.Input.Candidate;

        var listed = candidate.Skills.FirstOrDefault(s => SkillCatalog.Satisfies(s.Name, skill));
        if (listed is not null)
        {
            return Result(criterion, skill, MatchOutcome.Matched, MatchExplanationCodes.SkillListed, weight, 1, listed.Name,
                Evidence(listed.Evidence), MatchEvidenceSource.Skills, null, 1);
        }

        var terms = SkillCatalog.GetSearchTerms(skill);
        var mention = context.Passages.FirstOrDefault(p => terms.Any(term => MatchText.ContainsTerm(context.NormalizedText(p), term)));
        if (mention is not null)
        {
            return Result(criterion, skill, MatchOutcome.Matched, MatchExplanationCodes.MentionedInResume, weight, 1, null,
                mention.Text, mention.Source, mention.Label, 1);
        }

        if (context.SemanticHits is not null
            && context.SemanticHits.TryGetValue(skill, out var hit)
            && hit.Similarity >= context.Settings.SemanticThreshold)
        {
            return Result(criterion, skill, MatchOutcome.Semantic, MatchExplanationCodes.SemanticallySimilar, weight,
                context.Settings.SemanticCredit, null, hit.Passage.Text, hit.Passage.Source, hit.Passage.Label,
                Math.Round(hit.Similarity, JobMatchConstants.CreditDecimals));
        }

        var related = context.AllCandidateSkills.FirstOrDefault(s => SkillCatalog.AreRelated(s.Name, skill));
        if (related is not null)
        {
            return Result(criterion, skill, MatchOutcome.Related, MatchExplanationCodes.RelatedSkill, weight,
                context.Settings.RelatedCredit, related.Name, Evidence(related.Evidence), MatchEvidenceSource.Skills, null, null);
        }

        return context.HasSkillData
            ? Result(criterion, skill, MatchOutcome.Missing, MatchExplanationCodes.NotFoundInResume, weight, 0)
            : Unknown(criterion, skill, MatchExplanationCodes.ResumeHasNoSkillData);
    }

    private static RequirementMatch EvaluateLanguage(Context context, string requirement, double weight)
    {
        var languageKey = LanguageCatalog.FindLanguage(requirement);
        var requiredLevel = LanguageCatalog.FindLevel(requirement);
        var candidate = context.Input.Candidate;

        var listed = candidate.Languages.FirstOrDefault(l =>
            languageKey is null
                ? MatchText.Normalize(l.Name) == MatchText.Normalize(requirement)
                : LanguageCatalog.FindLanguage(l.Name) == languageKey);
        if (listed is not null)
        {
            var candidateValue = listed.Level is null ? listed.Name : $"{listed.Name} ({listed.Level})";
            var candidateLevel = LanguageCatalog.FindLevel(listed.Level);
            return requiredLevel is not null && candidateLevel is not null && candidateLevel < requiredLevel
                ? Result(MatchCriterion.Language, requirement, MatchOutcome.NotMet, MatchExplanationCodes.LanguageLevelBelow, weight,
                    context.Settings.LanguageLevelBelowCredit, candidateValue, null, MatchEvidenceSource.Language, null, null)
                : Result(MatchCriterion.Language, requirement, MatchOutcome.Matched, MatchExplanationCodes.LanguageListed, weight, 1,
                    candidateValue, null, MatchEvidenceSource.Language, null, 1);
        }

        if (languageKey is not null)
        {
            var names = LanguageCatalog.GetNames(languageKey);
            var mention = context.Passages.FirstOrDefault(p => names.Any(name => MatchText.ContainsTerm(context.NormalizedText(p), name)));
            if (mention is not null)
            {
                return Result(MatchCriterion.Language, requirement, MatchOutcome.Matched, MatchExplanationCodes.MentionedInResume, weight, 1,
                    null, mention.Text, mention.Source, mention.Label, 1);
            }
        }

        return candidate.Languages.Count > 0
            ? Result(MatchCriterion.Language, requirement, MatchOutcome.Missing, MatchExplanationCodes.NotFoundInResume, weight, 0)
            : Unknown(MatchCriterion.Language, requirement, MatchExplanationCodes.ResumeHasNoLanguages);
    }

    private static RequirementMatch EvaluateExperience(JobMatchInput input, int minimumYears, double weight)
    {
        var requirement = minimumYears.ToString(CultureInfo.InvariantCulture);
        var total = ExperienceYears.Calculate(input.Candidate.Experiences, input.ReferenceDate);
        var years = total.Years.ToString("0.#", CultureInfo.InvariantCulture);

        if (total.Years >= minimumYears)
        {
            return Result(MatchCriterion.Experience, requirement, MatchOutcome.Matched, MatchExplanationCodes.ExperienceYearsMet, weight, 1,
                years, null, MatchEvidenceSource.Experience, null, 1);
        }

        // Fewer dated years than asked is only a verdict when every position is dated.
        return total.PositionCount == 0 || total.HasUndatedPositions
            ? Unknown(MatchCriterion.Experience, requirement, MatchExplanationCodes.ExperienceDatesIncomplete, years)
            : Result(MatchCriterion.Experience, requirement, MatchOutcome.NotMet, MatchExplanationCodes.ExperienceYearsBelow, weight, 0,
                years, null, MatchEvidenceSource.Experience, null, null);
    }

    private static IEnumerable<RequirementMatch> EvaluatePreferences(MatchJob job, MatchCandidatePreferences preferences, double weight)
    {
        yield return Preference(MatchCriterion.WorkMode, job.WorkMode.ToString(), preferences.WorkModes.Count == 0,
            preferences.WorkModes.Contains(job.WorkMode), weight);

        yield return Preference(MatchCriterion.EmploymentType, job.EmploymentType.ToString(), preferences.EmploymentTypes.Count == 0,
            preferences.EmploymentTypes.Contains(job.EmploymentType), weight);

        if (string.IsNullOrWhiteSpace(job.Location))
        {
            yield break;
        }

        if (job.WorkMode == JobWorkMode.Remote)
        {
            yield return Result(MatchCriterion.Location, job.Location, MatchOutcome.Matched, MatchExplanationCodes.RemoteJob, weight, 1);
            yield break;
        }

        var jobLocation = MatchText.Normalize(job.Location);
        var matches = preferences.PreferredLocations
            .Select(MatchText.Normalize)
            .Any(location => location.Length > 0 && (MatchText.ContainsTerm(jobLocation, location) || MatchText.ContainsTerm(location, jobLocation)));
        yield return Preference(MatchCriterion.Location, job.Location, preferences.PreferredLocations.Count == 0, matches, weight);
    }

    private static RequirementMatch Preference(MatchCriterion criterion, string requirement, bool notSet, bool matches, double weight)
    {
        if (notSet)
        {
            return Unknown(criterion, requirement, MatchExplanationCodes.PreferenceNotSet);
        }

        return matches
            ? Result(criterion, requirement, MatchOutcome.Matched, MatchExplanationCodes.PreferenceMatches, weight, 1, null, null,
                MatchEvidenceSource.Preferences, null, 1)
            : Result(criterion, requirement, MatchOutcome.NotMet, MatchExplanationCodes.PreferenceDiffers, weight, 0, null, null,
                MatchEvidenceSource.Preferences, null, null);
    }

    private static RequirementMatch Result(
        MatchCriterion criterion,
        string requirement,
        MatchOutcome outcome,
        string explanation,
        double weight,
        double credit,
        string? candidateValue = null,
        string? evidence = null,
        MatchEvidenceSource? evidenceSource = null,
        string? evidenceLabel = null,
        double? confidence = null
    )
    {
        return new RequirementMatch(criterion, requirement, outcome, explanation, candidateValue, evidence, evidenceSource,
            evidenceLabel, confidence, weight, Math.Round(credit, JobMatchConstants.CreditDecimals));
    }

    /// <summary>Not evaluable: shown with its reason, weight 0 so it neither helps nor hurts the score.</summary>
    private static RequirementMatch Unknown(MatchCriterion criterion, string requirement, string explanation, string? candidateValue = null)
    {
        return new RequirementMatch(criterion, requirement, MatchOutcome.Unknown, explanation, candidateValue, null, null, null, null, 0, 0);
    }

    private static string? Evidence(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var masked = PersonalDataMasker.Mask(text.Trim());
        return masked.Length <= JobMatchConstants.MaxEvidenceCharacters ? masked : masked[..JobMatchConstants.MaxEvidenceCharacters];
    }

    private static IEnumerable<string> Distinct(IEnumerable<string> values)
    {
        return values
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v.Trim())
            .DistinctBy(SkillCatalog.GetKey);
    }

    private sealed class Context
    {
        private readonly Dictionary<string, string> _normalizedTexts = new();

        public Context(
            JobMatchInput input,
            IReadOnlyList<MatchPassage> passages,
            IReadOnlyDictionary<string, SemanticHit>? semanticHits,
            MatchScoringSettings settings
        )
        {
            Input = input;
            Passages = passages;
            SemanticHits = semanticHits;
            Settings = settings;

            // Skills listed under positions count as related evidence too, after the resume's skill list.
            AllCandidateSkills = input.Candidate.Skills
                .Concat(input.Candidate.Experiences.SelectMany(e => e.Skills).Select(s => new MatchCandidateSkill(s, null)))
                .ToList();
            HasSkillData = AllCandidateSkills.Count > 0 || passages.Count > 0;
        }

        public JobMatchInput Input { get; }
        public IReadOnlyList<MatchPassage> Passages { get; }
        public IReadOnlyDictionary<string, SemanticHit>? SemanticHits { get; }
        public MatchScoringSettings Settings { get; }
        public IReadOnlyList<MatchCandidateSkill> AllCandidateSkills { get; }
        public bool HasSkillData { get; }

        public string NormalizedText(MatchPassage passage)
        {
            if (!_normalizedTexts.TryGetValue(passage.ContentHash, out var normalized))
            {
                normalized = MatchText.Normalize(passage.Text);
                _normalizedTexts[passage.ContentHash] = normalized;
            }

            return normalized;
        }
    }
}
