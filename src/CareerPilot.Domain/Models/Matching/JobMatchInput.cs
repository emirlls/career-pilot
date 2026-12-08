using System;

namespace CareerPilot.Models.Matching;

/// <param name="ReferenceDate">"Now" for current positions, fixed when the match was requested so a rerun gives the same years.</param>
public record JobMatchInput(MatchCandidate Candidate, MatchJob Job, DateTime ReferenceDate);
