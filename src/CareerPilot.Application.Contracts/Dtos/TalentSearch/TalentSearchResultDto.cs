using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentSearch;

/// <param name="ComparedCount">Candidates compared; at most the search limit, most recently changed first.</param>
/// <param name="PoolTruncated">More candidates matched the filters than were compared.</param>
/// <param name="TextMode">How the free text was compared, or <c>None</c> without text.</param>
/// <param name="SemanticMatchingUsed">Whether skills were also compared by meaning, not only by name.</param>
public record TalentSearchResultDto(
    long TotalCount,
    IReadOnlyList<TalentSearchItemDto> Items,
    int ComparedCount,
    bool PoolTruncated,
    TalentTextSearchMode TextMode,
    bool SemanticMatchingUsed
);
