using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Models.Matching;

namespace CareerPilot.Matching;

/// <summary>Total professional experience from dated positions; overlapping periods count once.</summary>
public static class ExperienceYears
{
    /// <param name="Years">Total of the dated positions, rounded to one decimal.</param>
    /// <param name="HasUndatedPositions">At least one position lacks a start or an end, so the total may be low.</param>
    public record Total(double Years, bool HasUndatedPositions, int PositionCount);

    public static Total Calculate(IReadOnlyList<MatchCandidateExperience> experiences, DateTime referenceDate)
    {
        var referenceMonth = referenceDate.Year * 12 + referenceDate.Month - 1;
        var periods = new List<(int Start, int End)>();
        var undated = 0;

        foreach (var experience in experiences)
        {
            var start = ParseMonth(experience.StartDate, isEnd: false);
            var end = experience.IsCurrent ? referenceMonth : ParseMonth(experience.EndDate, isEnd: true);
            if (start is null || end is null || end < start)
            {
                undated++;
                continue;
            }

            periods.Add((start.Value, Math.Min(end.Value, referenceMonth)));
        }

        var months = 0;
        var covered = -1;
        foreach (var (start, end) in periods.OrderBy(p => p.Start))
        {
            var from = Math.Max(start, covered + 1);
            if (end >= from)
            {
                months += end - from + 1;
                covered = end;
            }
        }

        return new Total(Math.Round(months / 12d, 1, MidpointRounding.AwayFromZero), undated > 0, experiences.Count);
    }

    /// <summary>Months since year 0 of <c>YYYY</c> or <c>YYYY-MM</c>; a bare year starts in January and ends in December.</summary>
    private static int? ParseMonth(string? value, bool isEnd)
    {
        if (string.IsNullOrWhiteSpace(value) || !int.TryParse(value[..ResumeParseConstants.YearOnlyDateLength], NumberStyles.None,
                CultureInfo.InvariantCulture, out var year))
        {
            return null;
        }

        var month = value.Length > ResumeParseConstants.YearOnlyDateLength
            && int.TryParse(value[(ResumeParseConstants.YearOnlyDateLength + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : isEnd ? 12 : 1;

        return month is < 1 or > 12 ? null : year * 12 + month - 1;
    }
}
