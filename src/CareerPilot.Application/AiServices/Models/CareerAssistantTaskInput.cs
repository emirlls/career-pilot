using System.Collections.Generic;

namespace CareerPilot.AiServices.Models;

/// <summary>Stored as the task input; the sources are searched when the task runs, so they are never stale.</summary>
public sealed record CareerAssistantTaskInput(string Question, IReadOnlyList<ChatCompletionMessage> History);
