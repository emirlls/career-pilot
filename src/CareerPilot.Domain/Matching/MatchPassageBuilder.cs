using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Models.Matching;

namespace CareerPilot.Matching;

/// <summary>
/// Splits a resume into short, masked passages: experiences (title, company, description and skills, split at line
/// and sentence boundaries), education and certifications. Each passage is evidence on its own and is embedded
/// separately, instead of one vector for the whole resume.
/// </summary>
public static partial class MatchPassageBuilder
{
    private const string Separator = " — ";
    private const string SkillsPrefix = "Beceriler: ";

    public static IReadOnlyList<MatchPassage> Build(MatchCandidate candidate)
    {
        var passages = new List<MatchPassage>();

        foreach (var experience in candidate.Experiences)
        {
            var label = Join(experience.Title, experience.Company);
            var segments = SplitIntoSegments(experience.Description).ToList();
            if (experience.Skills.Count > 0)
            {
                segments.Add(SkillsPrefix + string.Join(", ", experience.Skills.Select(s => s.Trim())));
            }

            if (segments.Count == 0 && label is not null)
            {
                segments.Add(label);
            }

            foreach (var body in Pack(segments, MaxBodyLength(label)))
            {
                Add(passages, label is null || body == label ? body : label + "\n" + body, MatchEvidenceSource.Experience, label);
            }
        }

        foreach (var education in candidate.Education)
        {
            var text = Join(Join(education.Degree, education.Field), education.Institution);
            Add(passages, text, MatchEvidenceSource.Education, text);
        }

        foreach (var certification in candidate.Certifications)
        {
            Add(passages, certification, MatchEvidenceSource.Certification, null);
        }

        return passages
            .DistinctBy(p => p.ContentHash)
            .Take(JobMatchConstants.MaxPassageCount)
            .ToList();
    }

    /// <summary>
    /// Splits free text (a job posting, a note) into masked passages the same way experience descriptions are split;
    /// every passage starts with <paramref name="label"/> so it can be read on its own.
    /// </summary>
    /// <param name="extraSegments">Short lines kept whole, e.g. a requirement list.</param>
    public static IReadOnlyList<string> BuildText(string? label, string? text, IEnumerable<string>? extraSegments = null)
    {
        label = string.IsNullOrWhiteSpace(label) ? null : Truncate(label.Trim(), JobMatchConstants.MaxPassageCharacters / 4);
        var segments = SplitIntoSegments(text).ToList();
        segments.AddRange((extraSegments ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()));
        if (segments.Count == 0 && label is not null)
        {
            segments.Add(label);
        }

        var passages = new List<MatchPassage>();
        foreach (var body in Pack(segments, MaxBodyLength(label)))
        {
            Add(passages, label is null || body == label ? body : label + "\n" + body, MatchEvidenceSource.Experience, null);
        }

        return passages
            .DistinctBy(p => p.ContentHash)
            .Take(JobMatchConstants.MaxPassageCount)
            .Select(p => p.Text)
            .ToList();
    }

    private static void Add(List<MatchPassage> passages, string? text, MatchEvidenceSource source, string? label)
    {
        var masked = PersonalDataMasker.Mask(text ?? string.Empty).Trim();
        if (masked.Length == 0)
        {
            return;
        }

        masked = Truncate(masked, JobMatchConstants.MaxPassageCharacters);
        passages.Add(new MatchPassage(ContentHasher.Hash(masked), masked, source, label is null ? null : PersonalDataMasker.Mask(label)));
    }

    private static int MaxBodyLength(string? label)
    {
        return JobMatchConstants.MaxPassageCharacters - (label is null ? 0 : label.Length + 1);
    }

    /// <summary>Lines and bullet points first, then sentences; a sentence longer than a passage is cut.</summary>
    private static IEnumerable<string> SplitIntoSegments(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            yield break;
        }

        foreach (var line in LineBreak().Split(description))
        {
            var trimmed = Bullet().Replace(line, string.Empty).Trim();
            if (trimmed.Length > 0)
            {
                foreach (var sentence in SentenceEnd().Split(trimmed).Select(s => s.Trim()).Where(s => s.Length > 0))
                {
                    yield return sentence;
                }
            }
        }
    }

    /// <summary>Greedily joins segments into passages of at most <paramref name="maxLength"/> characters.</summary>
    private static IEnumerable<string> Pack(IReadOnlyList<string> segments, int maxLength)
    {
        maxLength = Math.Max(maxLength, JobMatchConstants.MaxPassageCharacters / 2);
        var current = new StringBuilder();
        foreach (var segment in segments.Select(s => Truncate(s, maxLength)))
        {
            if (current.Length > 0 && current.Length + 1 + segment.Length > maxLength)
            {
                yield return current.ToString();
                current.Clear();
            }

            if (current.Length > 0)
            {
                current.Append(' ');
            }

            current.Append(segment);
        }

        if (current.Length > 0)
        {
            yield return current.ToString();
        }
    }

    private static string? Join(string? first, string? second)
    {
        var parts = new[] { first?.Trim(), second?.Trim() }.Where(p => !string.IsNullOrEmpty(p)).ToArray();
        return parts.Length == 0 ? null : string.Join(Separator, parts);
    }

    private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value[..maxLength].TrimEnd();

    [GeneratedRegex(@"\r?\n")]
    private static partial Regex LineBreak();

    [GeneratedRegex(@"^\s*([-*•·▪]|\d+[.)])\s+")]
    private static partial Regex Bullet();

    [GeneratedRegex(@"(?<=[.!?])\s+(?=\p{Lu})")]
    private static partial Regex SentenceEnd();
}
