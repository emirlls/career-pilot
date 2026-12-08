using CareerPilot.Constants;
using CareerPilot.Dtos.CareerAssistant;
using FluentValidation;

namespace CareerPilot.Validations.CareerAssistant;

public class CareerAssistantQuestionDtoValidator : AbstractValidator<CareerAssistantQuestionDto>
{
    public CareerAssistantQuestionDtoValidator()
    {
        RuleFor(x => x.Question).NotEmpty().MaximumLength(CareerAssistantConstants.QuestionMaxLength);
        RuleFor(x => x.History!.Count)
            .LessThanOrEqualTo(CareerAssistantConstants.MaxHistoryMessages)
            .When(x => x.History is not null)
            .OverridePropertyName(nameof(CareerAssistantQuestionDto.History));
        RuleForEach(x => x.History).NotNull().ChildRules(message =>
        {
            message.RuleFor(m => m.Role).IsInEnum();
            message.RuleFor(m => m.Content).NotEmpty().MaximumLength(CareerAssistantConstants.HistoryMessageMaxLength);
        });
    }
}
