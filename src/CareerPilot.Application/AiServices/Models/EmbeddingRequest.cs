using System.Collections.Generic;

namespace CareerPilot.AiServices.Models;

/// <param name="InputType"><see cref="Constants.EmbeddingConstants.QueryInputType"/> for requirements,
/// <see cref="Constants.EmbeddingConstants.DocumentInputType"/> for resume passages.</param>
public sealed record EmbeddingRequest(string InputType, IReadOnlyList<string> Inputs);
