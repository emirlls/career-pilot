using System;
using CareerPilot.Constants;

namespace CareerPilot.Assistant;

/// <summary>Retrieval settings of the career assistant (configuration section <c>Assistant</c>); out-of-range values are clamped.</summary>
public class CareerAssistantOptions
{
    public int MaxSources { get; set; } = CareerAssistantConstants.DefaultMaxSources;

    /// <summary>Cosine similarity a passage needs to be offered to the model; not yet calibrated on real questions.</summary>
    public double MinSourceSimilarity { get; set; } = CareerAssistantConstants.DefaultMinSourceSimilarity;

    /// <summary>Share of the question's words a passage needs when the embedding model is unavailable.</summary>
    public double MinLexicalOverlap { get; set; } = CareerAssistantConstants.DefaultMinLexicalOverlap;

    public int GetMaxSources() => Math.Clamp(MaxSources, 1, CareerAssistantConstants.MaxSourcesLimit);

    public double GetMinSourceSimilarity() => double.IsFinite(MinSourceSimilarity) ? Math.Clamp(MinSourceSimilarity, 0, 1) : CareerAssistantConstants.DefaultMinSourceSimilarity;

    public double GetMinLexicalOverlap() => double.IsFinite(MinLexicalOverlap) ? Math.Clamp(MinLexicalOverlap, 0, 1) : CareerAssistantConstants.DefaultMinLexicalOverlap;
}
