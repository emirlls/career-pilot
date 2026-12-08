using System.Collections.Generic;

namespace CareerPilot.Dtos.CareerAssistant;

/// <param name="History">Up to the last few turns; sources are searched for <paramref name="Question"/> only.</param>
public record CareerAssistantQuestionDto(string Question, IReadOnlyList<CareerAssistantMessageDto>? History);
