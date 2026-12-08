using System.Text.RegularExpressions;
using CareerPilot.Extensions;

namespace CareerPilot.Matching;

/// <summary>Text helpers shared by the matching rules: one normalisation and one whole-term search.</summary>
public static partial class MatchText
{
    /// <summary>Case-insensitive (Turkish i included) with single spaces; the form every comparison uses.</summary>
    public static string Normalize(string? value)
    {
        var key = value.ToComparisonKey();
        return key.Length == 0 ? key : Whitespace().Replace(key, " ");
    }

    /// <summary>
    /// Whether <paramref name="normalizedText"/> contains <paramref name="normalizedTerm"/> as a whole term: "java"
    /// is not found in "javascript", "c" not in "c#" and ".net" not in "asp.net". Turkish suffixes after an
    /// apostrophe ("Docker'ı") still count.
    /// </summary>
    public static bool ContainsTerm(string normalizedText, string normalizedTerm)
    {
        if (normalizedTerm.Length == 0 || normalizedText.Length < normalizedTerm.Length)
        {
            return false;
        }

        var start = 0;
        while ((start = normalizedText.IndexOf(normalizedTerm, start, System.StringComparison.Ordinal)) >= 0)
        {
            var end = start + normalizedTerm.Length;
            var startsClean = start == 0 || !IsTermCharacter(normalizedText[start - 1]);
            var endsClean = end == normalizedText.Length || !IsTermCharacter(normalizedText[end]);
            if (startsClean && endsClean)
            {
                return true;
            }

            start++;
        }

        return false;
    }

    private static bool IsTermCharacter(char character) => char.IsLetterOrDigit(character) || character is '+' or '#';

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
