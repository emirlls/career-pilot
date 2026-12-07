using System.ComponentModel.DataAnnotations;
using CareerPilot.Enums.AiTasks;

namespace CareerPilot.Dtos.AiTasks;

public sealed class AiChatMessageDto
{
    [EnumDataType(typeof(AiChatRole))]
    public AiChatRole Role { get; set; }

    [Required, StringLength(12000, MinimumLength = 1)]
    public string Content { get; set; } = string.Empty;
}
