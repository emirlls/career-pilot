using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using FluentValidation;

namespace CareerPilot.Validations.Jobs;

/// <summary>Checks the AI service's answer against the same limits a job accepts, so a draft can always be saved.</summary>
public class JobRequirementsDtoValidator : AbstractValidator<JobRequirementsDto>
{
    public JobRequirementsDtoValidator()
    {
        RuleFor(x => x.RequiredSkills).NotNull();
        RuleFor(x => x.RequiredSkills.Count).LessThanOrEqualTo(JobConstants.MaxSkillCount).When(x => x.RequiredSkills is not null);
        RuleForEach(x => x.RequiredSkills).NotEmpty().MaximumLength(JobConstants.SkillMaxLength);

        RuleFor(x => x.PreferredSkills).NotNull();
        RuleFor(x => x.PreferredSkills.Count).LessThanOrEqualTo(JobConstants.MaxSkillCount).When(x => x.PreferredSkills is not null);
        RuleForEach(x => x.PreferredSkills).NotEmpty().MaximumLength(JobConstants.SkillMaxLength);

        RuleFor(x => x.LanguageRequirements).NotNull();
        RuleFor(x => x.LanguageRequirements.Count).LessThanOrEqualTo(JobConstants.MaxLanguageCount).When(x => x.LanguageRequirements is not null);
        RuleForEach(x => x.LanguageRequirements).NotEmpty().MaximumLength(JobConstants.SkillMaxLength);

        RuleFor(x => x.MinimumExperienceYears).InclusiveBetween(JobConstants.MinExperienceYears, JobConstants.MaxExperienceYears);
        RuleFor(x => x.MaximumExperienceYears).InclusiveBetween(JobConstants.MinExperienceYears, JobConstants.MaxExperienceYears);
        RuleFor(x => x.MaximumExperienceYears)
            .GreaterThanOrEqualTo(x => x.MinimumExperienceYears)
            .When(x => x.MinimumExperienceYears is not null && x.MaximumExperienceYears is not null);
        RuleFor(x => x.WorkMode).IsInEnum();
        RuleFor(x => x.EmploymentType).IsInEnum();
        RuleFor(x => x.Location).MaximumLength(JobConstants.LocationMaxLength);
    }
}
