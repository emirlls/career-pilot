using System;
using System.Text.RegularExpressions;
using CareerPilot.Constants;

namespace CareerPilot.Validations.Documents;

/// <summary>Resume dates are <c>YYYY</c> or <c>YYYY-MM</c>; a year alone counts as January (start) or December (end).</summary>
internal static class ResumeDates
{
    private static readonly Regex Pattern = new(ResumeParseConstants.DatePattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool IsValid(string? value) => value is null || Pattern.IsMatch(value);

    public static bool IsOrdered(string? startDate, string? endDate)
    {
        if (startDate is null || endDate is null || !IsValid(startDate) || !IsValid(endDate))
        {
            return true;
        }

        var start = startDate.Length == ResumeParseConstants.YearOnlyDateLength
            ? startDate + ResumeParseConstants.YearStartMonthSuffix
            : startDate;
        var end = endDate.Length == ResumeParseConstants.YearOnlyDateLength
            ? endDate + ResumeParseConstants.YearEndMonthSuffix
            : endDate;

        return string.CompareOrdinal(end, start) >= 0;
    }
}
