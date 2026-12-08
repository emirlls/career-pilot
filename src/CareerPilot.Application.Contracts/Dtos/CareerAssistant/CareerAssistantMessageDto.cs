using CareerPilot.Enums;

namespace CareerPilot.Dtos.CareerAssistant;

/// <summary>An earlier turn of the conversation, sent back by the client for context.</summary>
public record CareerAssistantMessageDto(AiChatRole Role, string Content);
