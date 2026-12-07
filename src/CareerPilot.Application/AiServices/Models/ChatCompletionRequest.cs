using System.Collections.Generic;

namespace CareerPilot.AiServices.Models;

/// <summary>The input of an AI chat task; stored as the task's JSON input.</summary>
public sealed record ChatCompletionRequest(IReadOnlyList<ChatCompletionMessage> Messages, double Temperature);
