using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using FluentValidation;

namespace CareerPilot.Validations.AiTasks;

public class AiChatMessageDtoValidator : AbstractValidator<AiChatMessageDto>
{
    public AiChatMessageDtoValidator()
    {
        RuleFor(x => x.Role).IsInEnum();
        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(AiTaskConstants.MessageContentMaxLength);
    }
}
