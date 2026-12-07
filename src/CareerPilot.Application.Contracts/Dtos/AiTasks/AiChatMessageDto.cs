using CareerPilot.Enums;

namespace CareerPilot.Dtos.AiTasks;

public record AiChatMessageDto(AiChatRole Role, string Content);
