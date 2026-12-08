using CareerPilot.Constants;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.TalentSearch;

public class TalentSearchDtoValidator : PagedListInputValidator<TalentSearchDto>
{
    public TalentSearchDtoValidator()
    {
        RuleFor(x => x.MaxResultCount).LessThanOrEqualTo(TalentConstants.MaxSearchPageSize);
        RuleFor(x => x.RequiredSkills!.Count).LessThanOrEqualTo(TalentConstants.MaxSearchSkills).When(x => x.RequiredSkills is not null);
        RuleForEach(x => x.RequiredSkills).NotEmpty().MaximumLength(JobConstants.SkillMaxLength);
        RuleFor(x => x.PreferredSkills!.Count).LessThanOrEqualTo(TalentConstants.MaxSearchSkills).When(x => x.PreferredSkills is not null);
        RuleForEach(x => x.PreferredSkills).NotEmpty().MaximumLength(JobConstants.SkillMaxLength);
        RuleFor(x => x.LanguageRequirements!.Count)
            .LessThanOrEqualTo(TalentConstants.MaxSearchLanguages)
            .When(x => x.LanguageRequirements is not null);
        RuleForEach(x => x.LanguageRequirements).NotEmpty().MaximumLength(JobConstants.SkillMaxLength);
        RuleFor(x => x.MinimumExperienceYears).InclusiveBetween(JobConstants.MinExperienceYears, JobConstants.MaxExperienceYears);
        RuleFor(x => x.Text).MaximumLength(TalentConstants.SearchTextMaxLength);
        RuleFor(x => x.Tag).MaximumLength(TalentConstants.TagMaxLength);
        RuleFor(x => x)
            .Must(HasCriterion)
            .WithMessage("Give at least one skill, language, experience or search text.");
    }

    private static bool HasCriterion(TalentSearchDto input)
    {
        return input.RequiredSkills is { Count: > 0 }
               || input.PreferredSkills is { Count: > 0 }
               || input.LanguageRequirements is { Count: > 0 }
               || input.MinimumExperienceYears is not null
               || !string.IsNullOrWhiteSpace(input.Text);
    }
}
