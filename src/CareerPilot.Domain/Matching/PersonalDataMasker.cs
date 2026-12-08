using System.Text.RegularExpressions;

namespace CareerPilot.Matching;

/// <summary>
/// Removes contact details that may sit inside resume passages before they are embedded or shown as evidence:
/// matching needs what someone did, not how to reach them.
/// </summary>
public static partial class PersonalDataMasker
{
    public const string EmailPlaceholder = "[e-posta]";
    public const string PhonePlaceholder = "[telefon]";
    public const string LinkPlaceholder = "[bağlantı]";

    public static string Mask(string text)
    {
        var masked = Email().Replace(text, EmailPlaceholder);
        masked = Link().Replace(masked, LinkPlaceholder);
        return Phone().Replace(masked, PhonePlaceholder);
    }

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")]
    private static partial Regex Email();

    [GeneratedRegex(@"(https?://|www\.)\S+", RegexOptions.IgnoreCase)]
    private static partial Regex Link();

    /// <summary>Ten or more digits, optionally with a leading +, spaces, dots, dashes or parentheses between them.</summary>
    [GeneratedRegex(@"(?<!\w)\+?\(?\d(?:[\s().-]*\d){9,}(?!\w)")]
    private static partial Regex Phone();
}
