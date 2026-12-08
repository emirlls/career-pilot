using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Validations.Documents;
using FluentValidation;

namespace CareerPilot.Validations.IndividualProfiles;

public class ProfileEducationDtoValidator : AbstractValidator<ProfileEducationDto>
{
    public ProfileEducationDtoValidator()
    {
        RuleFor(x => x.Institution).NotEmpty().MaximumLength(IndividualProfileConstants.InstitutionMaxLength);
        RuleFor(x => x.Degree).MaximumLength(IndividualProfileConstants.DegreeMaxLength);
        RuleFor(x => x.Field).MaximumLength(IndividualProfileConstants.FieldMaxLength);
        RuleFor(x => x.StartDate).Must(ResumeDates.IsValid);
        RuleFor(x => x.EndDate)
            .Must(ResumeDates.IsValid)
            .Must((education, endDate) => ResumeDates.IsOrdered(education.StartDate, endDate))
            .WithMessage("'{PropertyName}' must not be before the start date.");
    }
}
