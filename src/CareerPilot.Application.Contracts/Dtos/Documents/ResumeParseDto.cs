using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Documents;

/// <param name="ExtractedText">The text the AI service read from the file; set once the parse completed.</param>
/// <param name="ProfileAppliedFields">Profile fields filled from this parse when it was approved.</param>
public record ResumeParseDto(
    Guid Id,
    Guid ResumeDocumentId,
    int Version,
    ResumeParseStatus Status,
    string? ExtractedText,
    ParsedResumeDto? Result,
    string? ModelName,
    string? PromptVersion,
    string? FailureCode,
    int AttemptCount,
    DateTime CreationTime,
    DateTime? CompletedAt,
    DateTime? ProfileAppliedAt,
    IReadOnlyList<string> ProfileAppliedFields
);
