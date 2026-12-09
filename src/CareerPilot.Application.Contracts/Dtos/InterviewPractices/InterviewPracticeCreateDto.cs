using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.InterviewPractices;

/// <param name="TargetRole">The role the user practises for.</param>
/// <param name="Requirements">Skills and requirements the user types, as on a job posting; the questions lean on them.</param>
public record InterviewPracticeCreateDto(
    string TargetRole,
    IReadOnlyList<string>? Requirements,
    int? QuestionCount,
    InterviewLanguage? Language
);
