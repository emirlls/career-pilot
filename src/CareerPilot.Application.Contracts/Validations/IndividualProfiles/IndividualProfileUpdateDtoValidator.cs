using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using FluentValidation;

namespace CareerPilot.Validations.IndividualProfiles;

public class IndividualProfileUpdateDtoValidator : AbstractValidator<IndividualProfileUpdateDto>
{
    public IndividualProfileUpdateDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(IndividualProfileConstants.FirstNameMaxLength);
        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(IndividualProfileConstants.LastNameMaxLength);
        RuleFor(x => x.Headline).MaximumLength(IndividualProfileConstants.HeadlineMaxLength);
        RuleFor(x => x.Location).MaximumLength(IndividualProfileConstants.LocationMaxLength);
        RuleFor(x => x.Summary).MaximumLength(IndividualProfileConstants.SummaryMaxLength);
        RuleFor(x => x.CareerGoal).MaximumLength(IndividualProfileConstants.CareerGoalMaxLength);
        RuleFor(x => x.WorkPreference).MaximumLength(IndividualProfileConstants.WorkPreferenceMaxLength);
    }
}
