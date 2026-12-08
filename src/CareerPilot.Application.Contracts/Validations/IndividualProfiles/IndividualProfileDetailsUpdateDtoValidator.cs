using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using FluentValidation;

namespace CareerPilot.Validations.IndividualProfiles;

public class IndividualProfileDetailsUpdateDtoValidator : AbstractValidator<IndividualProfileDetailsUpdateDto>
{
    public IndividualProfileDetailsUpdateDtoValidator()
    {
        RuleFor(x => x.Experiences).NotNull();
        RuleFor(x => x.Experiences.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxExperienceCount).When(x => x.Experiences is not null);
        RuleForEach(x => x.Experiences).NotNull().SetValidator(new ProfileExperienceDtoValidator());

        RuleFor(x => x.Education).NotNull();
        RuleFor(x => x.Education.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxEducationCount).When(x => x.Education is not null);
        RuleForEach(x => x.Education).NotNull().SetValidator(new ProfileEducationDtoValidator());

        RuleFor(x => x.Skills).NotNull();
        RuleFor(x => x.Skills.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxSkillCount).When(x => x.Skills is not null);
        RuleForEach(x => x.Skills).NotEmpty().MaximumLength(IndividualProfileConstants.SkillNameMaxLength);

        RuleFor(x => x.Languages).NotNull();
        RuleFor(x => x.Languages.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxLanguageCount).When(x => x.Languages is not null);
        RuleForEach(x => x.Languages).NotNull().SetValidator(new ProfileLanguageDtoValidator());

        RuleFor(x => x.Certifications).NotNull();
        RuleFor(x => x.Certifications.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxCertificationCount).When(x => x.Certifications is not null);
        RuleForEach(x => x.Certifications).NotNull().SetValidator(new ProfileCertificationDtoValidator());

        RuleFor(x => x.TargetPositions).NotNull();
        RuleFor(x => x.TargetPositions.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxTargetPositionCount).When(x => x.TargetPositions is not null);
        RuleForEach(x => x.TargetPositions).NotEmpty().MaximumLength(IndividualProfileConstants.TargetPositionMaxLength);

        RuleFor(x => x.PreferredLocations).NotNull();
        RuleFor(x => x.PreferredLocations.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxPreferredLocationCount).When(x => x.PreferredLocations is not null);
        RuleForEach(x => x.PreferredLocations).NotEmpty().MaximumLength(IndividualProfileConstants.PreferredLocationMaxLength);

        RuleFor(x => x.WorkModes).NotNull();
        RuleFor(x => x.WorkModes.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxWorkModeCount).When(x => x.WorkModes is not null);
        RuleForEach(x => x.WorkModes).IsInEnum();

        RuleFor(x => x.EmploymentTypes).NotNull();
        RuleFor(x => x.EmploymentTypes.Count).LessThanOrEqualTo(IndividualProfileConstants.MaxEmploymentTypeCount).When(x => x.EmploymentTypes is not null);
        RuleForEach(x => x.EmploymentTypes).IsInEnum();
    }
}
