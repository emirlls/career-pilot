using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.CareerAssistant;

/// <param name="Id">The marker used in the answer text, e.g. <c>S1</c> for "[S1]".</param>
/// <param name="SourceId">The resume document, job or note the passage comes from.</param>
/// <param name="Excerpt">The beginning of the cited passage.</param>
public record CareerAssistantCitationDto(
    string Id,
    AssistantSourceType SourceType,
    Guid SourceId,
    string Label,
    string Excerpt
);
