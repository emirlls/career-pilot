using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.Jobs;

public class JobSaveDtoValidator : AbstractValidator<JobSaveDto>
{
    public JobSaveDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(JobConstants.TitleMaxLength);
        RuleFor(x => x.CompanyName)
            .NotEmpty()
            .MaximumLength(JobConstants.CompanyNameMaxLength);
        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(JobConstants.DescriptionMaxLength);

        RuleFor(x => x.RequiredSkills!.Count)
            .LessThanOrEqualTo(JobConstants.MaxSkillCount)
            .When(x => x.RequiredSkills is not null);
        RuleForEach(x => x.RequiredSkills)
            .NotEmpty()
            .MaximumLength(JobConstants.SkillMaxLength);
        RuleFor(x => x.PreferredSkills!.Count)
            .LessThanOrEqualTo(JobConstants.MaxSkillCount)
            .When(x => x.PreferredSkills is not null);
        RuleForEach(x => x.PreferredSkills)
            .NotEmpty()
            .MaximumLength(JobConstants.SkillMaxLength);
        RuleFor(x => x.LanguageRequirements!.Count)
            .LessThanOrEqualTo(JobConstants.MaxLanguageCount)
            .When(x => x.LanguageRequirements is not null);
        RuleForEach(x => x.LanguageRequirements)
            .NotEmpty()
            .MaximumLength(JobConstants.SkillMaxLength);

        RuleFor(x => x.MinimumExperienceYears)
            .InclusiveBetween(JobConstants.MinExperienceYears, JobConstants.MaxExperienceYears)
            .When(x => x.MinimumExperienceYears.HasValue);
        RuleFor(x => x.MaximumExperienceYears)
            .InclusiveBetween(JobConstants.MinExperienceYears, JobConstants.MaxExperienceYears)
            .When(x => x.MaximumExperienceYears.HasValue);
        RuleFor(x => x.MaximumExperienceYears)
            .GreaterThanOrEqualTo(x => x.MinimumExperienceYears)
            .When(x => x.MinimumExperienceYears.HasValue && x.MaximumExperienceYears.HasValue);

        RuleFor(x => x.Location).MaximumLength(JobConstants.LocationMaxLength);
        RuleFor(x => x.WorkMode).IsInEnum();
        RuleFor(x => x.EmploymentType).IsInEnum();
        RuleFor(x => x.SourceUrl)
            .MaximumLength(JobConstants.SourceUrlMaxLength)
            .HttpUrl();
    }
}
