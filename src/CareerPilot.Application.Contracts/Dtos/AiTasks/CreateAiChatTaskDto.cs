using System.ComponentModel.DataAnnotations;

namespace CareerPilot.Dtos.AiTasks;

public sealed class CreateAiChatTaskDto
{
    [Required, MinLength(1), MaxLength(32)]
    public List<AiChatMessageDto> Messages { get; set; } = [];

    [Range(0, 1)]
    public double Temperature { get; set; } = 0.2;
}
