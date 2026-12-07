using System.Collections.Generic;

namespace CareerPilot.Dtos.AiTasks;

/// <param name="Messages">The conversation sent to the local model, oldest first.</param>
/// <param name="Temperature">Sampling temperature between 0 and 1; lower is more deterministic.</param>
public record AiChatTaskCreateDto(IReadOnlyList<AiChatMessageDto> Messages, double? Temperature);
