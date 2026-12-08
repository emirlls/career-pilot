using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CareerPilot.Matching;

/// <summary>Spoken language names in Turkish and English, and CEFR levels read from free text.</summary>
public static partial class LanguageCatalog
{
    private static readonly (string Key, string[] Names)[] Languages =
    [
        ("english", ["ingilizce", "english", "ing."]),
        ("german", ["almanca", "german", "deutsch"]),
        ("french", ["fransizca", "fransızca", "french", "français"]),
        ("spanish", ["ispanyolca", "spanish", "español"]),
        ("italian", ["italyanca", "italian"]),
        ("russian", ["rusça", "rusca", "russian"]),
        ("arabic", ["arapça", "arapca", "arabic"]),
        ("turkish", ["türkçe", "turkce", "turkish"]),
        ("chinese", ["çince", "cince", "chinese", "mandarin"]),
        ("japanese", ["japonca", "japanese"]),
        ("korean", ["korece", "korean"]),
        ("dutch", ["felemenkçe", "hollandaca", "dutch"]),
        ("portuguese", ["portekizce", "portuguese"]),
        ("persian", ["farsça", "farsca", "persian", "farsi"]),
        ("greek", ["yunanca", "greek"])
    ];

    /// <summary>Level words mapped to the CEFR rank they at least mean (A1 = 1 … C2 = 6).</summary>
    private static readonly (string Word, int Rank)[] LevelWords =
    [
        ("anadil", 6), ("ana dil", 6), ("native", 6), ("mother tongue", 6),
        ("akıcı", 5), ("akici", 5), ("fluent", 5), ("ileri", 5), ("advanced", 5), ("proficient", 5),
        ("upper intermediate", 4), ("upper-intermediate", 4), ("iyi", 4), ("good", 4),
        ("orta", 3), ("intermediate", 3),
        ("temel", 2), ("başlangıç", 2), ("baslangic", 2), ("beginner", 2), ("elementary", 2), ("basic", 2)
    ];

    /// <summary>The language a text names ("İngilizce (B2)" → english), or <c>null</c> when it names none.</summary>
    public static string? FindLanguage(string text)
    {
        var normalized = MatchText.Normalize(text);
        return Languages
            .Where(language => language.Names.Any(name => MatchText.ContainsTerm(normalized, MatchText.Normalize(name))))
            .Select(language => language.Key)
            .FirstOrDefault();
    }

    /// <summary>Normalized names to look for in resume text.</summary>
    public static IReadOnlyList<string> GetNames(string languageKey)
    {
        return Languages.Where(l => l.Key == languageKey).SelectMany(l => l.Names).Select(MatchText.Normalize).ToList();
    }

    /// <summary>CEFR rank (A1 = 1 … C2 = 6) of a level text, or <c>null</c> when it states none.</summary>
    public static int? FindLevel(string? text)
    {
        var normalized = MatchText.Normalize(text);
        if (normalized.Length == 0)
        {
            return null;
        }

        var cefr = CefrLevel().Match(normalized);
        if (cefr.Success)
        {
            return (cefr.Groups[1].Value[0] - 'a') * 2 + (cefr.Groups[2].Value[0] - '0');
        }

        return LevelWords
            .Where(level => MatchText.ContainsTerm(normalized, MatchText.Normalize(level.Word)))
            .Select(level => (int?)level.Rank)
            .FirstOrDefault();
    }

    [GeneratedRegex(@"(?<![a-z0-9])([abc])([12])(?![a-z0-9])")]
    private static partial Regex CefrLevel();
}
