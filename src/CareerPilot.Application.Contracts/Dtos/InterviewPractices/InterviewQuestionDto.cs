using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.InterviewPractices;

public record InterviewQuestionDto(
    Guid Id,
    int Order,
    string Text,
    InterviewQuestionCategory Category,
    string? Answer,
    DateTime? AnsweredAt,
    InterviewFeedbackStatus FeedbackStatus,
    InterviewFeedbackDto? Feedback,
    string? FeedbackFailureCode
);
