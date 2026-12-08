namespace CareerPilot.Models.Matching;

/// <summary>The resume passage closest to a requirement and its cosine similarity.</summary>
public record SemanticHit(MatchPassage Passage, double Similarity);
