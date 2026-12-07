namespace CareerPilot.Extensions;

public static class StringExtensions
{
    /// <summary>Trims the value and turns empty / whitespace-only strings into <c>null</c>.</summary>
    public static string? TrimToNull(this string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
