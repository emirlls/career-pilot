using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using FluentValidation;

namespace CareerPilot.Validations.AiTasks;

public class AiChatTaskCreateDtoValidator : AbstractValidator<AiChatTaskCreateDto>
{
    public AiChatTaskCreateDtoValidator()
    {
        RuleFor(x => x.Messages).NotNull();
        RuleFor(x => x.Messages.Count)
            .InclusiveBetween(AiTaskConstants.MinMessageCount, AiTaskConstants.MaxMessageCount)
            .When(x => x.Messages is not null);
        RuleForEach(x => x.Messages).NotNull().SetValidator(new AiChatMessageDtoValidator());
        RuleFor(x => x.Messages.Sum(message => message.Content.Length))
            .LessThanOrEqualTo(AiTaskConstants.TotalContentMaxLength)
            .When(x => x.Messages is not null && x.Messages.All(message => message?.Content is not null))
            .OverridePropertyName(nameof(AiChatTaskCreateDto.Messages));

        RuleFor(x => x.Temperature)
            .InclusiveBetween(AiTaskConstants.MinTemperature, AiTaskConstants.MaxTemperature)
            .When(x => x.Temperature.HasValue);
    }
}
