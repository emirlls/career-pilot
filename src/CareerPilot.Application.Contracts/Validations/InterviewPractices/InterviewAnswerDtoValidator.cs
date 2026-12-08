using CareerPilot.Constants;
using CareerPilot.Dtos.InterviewPractices;
using FluentValidation;

namespace CareerPilot.Validations.InterviewPractices;

public class InterviewAnswerDtoValidator : AbstractValidator<InterviewAnswerDto>
{
    public InterviewAnswerDtoValidator()
    {
        RuleFor(x => x.Answer).NotEmpty().MaximumLength(InterviewPracticeConstants.AnswerMaxLength);
    }
}
