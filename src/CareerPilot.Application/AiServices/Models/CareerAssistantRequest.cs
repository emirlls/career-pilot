using System.Collections.Generic;

namespace CareerPilot.AiServices.Models;

/// <summary>A question with the passages found in the user's own documents; the model cites them by id.</summary>
public sealed record CareerAssistantRequest(
    string Question,
    IReadOnlyList<ChatCompletionMessage> History,
    IReadOnlyList<CareerAssistantSource> Sources
);

/// <param name="Id">The marker the answer cites, <c>S1</c>..<c>S12</c>.</param>
public sealed record CareerAssistantSource(string Id, string Title, string Text);
