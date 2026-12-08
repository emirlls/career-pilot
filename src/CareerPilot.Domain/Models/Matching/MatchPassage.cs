using CareerPilot.Enums;

namespace CareerPilot.Models.Matching;

/// <summary>A short, masked passage of the resume that can serve as evidence; embedded as a document.</summary>
/// <param name="ContentHash">SHA-256 of <paramref name="Text"/>; identifies the stored embedding.</param>
/// <param name="Label">Where it comes from, e.g. "Backend Developer — Acme".</param>
public record MatchPassage(string ContentHash, string Text, MatchEvidenceSource Source, string? Label);
