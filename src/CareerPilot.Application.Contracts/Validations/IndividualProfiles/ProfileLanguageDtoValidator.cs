using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using FluentValidation;

namespace CareerPilot.Validations.IndividualProfiles;

public class ProfileLanguageDtoValidator : AbstractValidator<ProfileLanguageDto>
{
    public ProfileLanguageDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(IndividualProfileConstants.LanguageNameMaxLength);
        RuleFor(x => x.Level).MaximumLength(IndividualProfileConstants.LanguageLevelMaxLength);
    }
}
