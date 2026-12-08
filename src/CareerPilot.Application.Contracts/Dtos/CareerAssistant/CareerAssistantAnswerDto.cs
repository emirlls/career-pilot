using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.CareerAssistant;

/// <summary>
/// The assistant's answer. When <see cref="Grounded"/> is <c>false</c> the answer does not rest on the user's own
/// documents and the client must say so; <see cref="Citations"/> lists only sources the answer actually cites.
/// </summary>
/// <param name="SearchedSourceCount">How many passages were offered to the model.</param>
public record CareerAssistantAnswerDto(
    string Answer,
    bool Grounded,
    AssistantRetrievalMode RetrievalMode,
    int SearchedSourceCount,
    IReadOnlyList<CareerAssistantCitationDto> Citations
);
