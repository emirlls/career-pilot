using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CareerPilot.Matching;

namespace CareerPilot.Assistant;

/// <summary>
/// The search used when the embedding model is unavailable: the share of the question's words found in a passage.
/// Words are compared by their first letters, so Turkish suffixes ("deneyimim", "deneyimi") still match.
/// </summary>
public static partial class LexicalSearch
{
    private const int StemLength = 5;
    private const int MinWordLength = 3;

    private static readonly HashSet<string> StopWords = new(StringComparer.Ordinal)
    {
        "ve", "veya", "ile", "için", "bir", "bu", "şu", "ne", "neler", "nasıl", "hangi", "mi", "mı", "mu", "mü", "da", "de",
        "ki", "çok", "daha", "en", "gibi", "olan", "olarak", "benim", "bana", "beni", "ben", "var", "yok", "nedir", "midir",
        "the", "and", "for", "what", "how", "which", "with", "my", "me", "is", "are", "was", "do", "does", "can", "about", "that", "this"
    };

    public static IReadOnlyList<string> Terms(string? text)
    {
        return Word().Matches(MatchText.Normalize(text))
            .Select(m => m.Value)
            .Where(w => !StopWords.Contains(w) && (w.Length >= MinWordLength || w.Any(c => c is '#' or '+')))
            .Select(w => w.Length > StemLength && w.All(char.IsLetter) ? w[..StemLength] : w)
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    /// <returns>Between 0 and 1; 0 when the question has no searchable words.</returns>
    public static double Overlap(IReadOnlyList<string> questionTerms, string passage)
    {
        if (questionTerms.Count == 0)
        {
            return 0;
        }

        var words = Word().Matches(MatchText.Normalize(passage)).Select(m => m.Value).ToHashSet(StringComparer.Ordinal);
        var found = questionTerms.Count(term => words.Contains(term) || words.Any(w => w.Length > term.Length && w.StartsWith(term, StringComparison.Ordinal)));
        return (double)found / questionTerms.Count;
    }

    [GeneratedRegex(@"[\p{L}\p{N}][\p{L}\p{N}#+.]*[\p{L}\p{N}#+]|[\p{L}\p{N}]")]
    private static partial Regex Word();
}
