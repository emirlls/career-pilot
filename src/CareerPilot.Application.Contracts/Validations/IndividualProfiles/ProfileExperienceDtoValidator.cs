using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Validations.Documents;
using FluentValidation;

namespace CareerPilot.Validations.IndividualProfiles;

public class ProfileExperienceDtoValidator : AbstractValidator<ProfileExperienceDto>
{
    public ProfileExperienceDtoValidator()
    {
        RuleFor(x => x.Company).NotEmpty().MaximumLength(IndividualProfileConstants.CompanyMaxLength);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(IndividualProfileConstants.TitleMaxLength);
        RuleFor(x => x.Description).MaximumLength(IndividualProfileConstants.ExperienceDescriptionMaxLength);
        RuleFor(x => x.StartDate).Must(ResumeDates.IsValid);
        RuleFor(x => x.EndDate)
            .Must(ResumeDates.IsValid)
            .Must((experience, endDate) => ResumeDates.IsOrdered(experience.StartDate, endDate))
            .WithMessage("'{PropertyName}' must not be before the start date.");
        RuleFor(x => x.EndDate)
            .Null()
            .When(x => x.IsCurrent)
            .WithMessage("A current position has no end date.");
    }
}
