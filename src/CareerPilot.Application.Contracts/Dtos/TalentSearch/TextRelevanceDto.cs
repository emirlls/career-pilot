using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentSearch;

/// <param name="Score">Cosine similarity (semantic) or the share of search words found (lexical), 0..1.</param>
/// <param name="IsRelevant">Whether the score passed the (not yet calibrated) threshold of its mode.</param>
/// <param name="Evidence">The closest resume passage; contact details are masked.</param>
public record TextRelevanceDto(TalentTextSearchMode Mode, double Score, bool IsRelevant, string? Evidence, string? EvidenceLabel);
