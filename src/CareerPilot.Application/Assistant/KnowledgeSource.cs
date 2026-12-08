using System;
using System.Collections.Generic;
using CareerPilot.AiServices.Models;
using CareerPilot.Enums;

namespace CareerPilot.Assistant;

/// <summary>One of the user's own documents (a resume, a saved job or a note) split into passages.</summary>
/// <param name="Label">Shown to the user next to a citation.</param>
public sealed record KnowledgeSource(
    AssistantSourceType Type,
    Guid SourceId,
    EmbeddingSourceType EmbeddingType,
    string Label,
    IReadOnlyList<KnowledgePassage> Passages
);

/// <param name="Title">What the model sees as the passage's heading; personal data is masked in it.</param>
public sealed record KnowledgePassage(string ContentHash, string Title, string Text);

public sealed record RetrievedPassage(KnowledgeSource Source, KnowledgePassage Passage, double Score);

public sealed record RetrievalResult(AssistantRetrievalMode Mode, IReadOnlyList<RetrievedPassage> Passages, AiServiceFailure? Failure)
{
    public static RetrievalResult NoSources() => new(AssistantRetrievalMode.NoSources, [], null);

    public static RetrievalResult Failed(AiServiceFailure failure) => new(AssistantRetrievalMode.Semantic, [], failure);
}
