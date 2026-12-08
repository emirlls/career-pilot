using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.InterviewPractices;

/// <param name="JobId">A saved personal job to practise for; its title is the default role.</param>
/// <param name="TargetRole">Required when no job is chosen.</param>
public record InterviewPracticeCreateDto(
    Guid? JobId,
    string? TargetRole,
    int? QuestionCount,
    InterviewLanguage? Language
);
