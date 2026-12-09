using CareerPilot.Constants;
using CareerPilot.Dtos.InterviewPractices;
using FluentValidation;

namespace CareerPilot.Validations.InterviewPractices;

public class InterviewPracticeCreateDtoValidator : AbstractValidator<InterviewPracticeCreateDto>
{
    public InterviewPracticeCreateDtoValidator()
    {
        RuleFor(x => x.TargetRole).NotEmpty().MaximumLength(InterviewPracticeConstants.TargetRoleMaxLength);
        RuleFor(x => x.Requirements!.Count).LessThanOrEqualTo(InterviewPracticeConstants.MaxRequirements)
            .When(x => x.Requirements is not null);
        RuleForEach(x => x.Requirements).MaximumLength(InterviewPracticeConstants.RequirementMaxLength);
        RuleFor(x => x.QuestionCount)
            .InclusiveBetween(InterviewPracticeConstants.MinQuestionCount, InterviewPracticeConstants.MaxQuestionCount)
            .When(x => x.QuestionCount.HasValue);
        RuleFor(x => x.Language).IsInEnum().When(x => x.Language.HasValue);
    }
}
