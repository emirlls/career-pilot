using CareerPilot.Enums;

namespace CareerPilot.AiServices.Models;

public sealed record ChatCompletionMessage(AiChatRole Role, string Content);
