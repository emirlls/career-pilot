using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

public class ResumeExperienceDtoValidator : AbstractValidator<ResumeExperienceDto>
{
    public ResumeExperienceDtoValidator()
    {
        RuleFor(x => x.Company).MaximumLength(ResumeParseConstants.CompanyMaxLength);
        RuleFor(x => x.Title).MaximumLength(ResumeParseConstants.TitleMaxLength);
        RuleFor(x => x.Description).MaximumLength(ResumeParseConstants.DescriptionMaxLength);
        RuleFor(x => x.Evidence).MaximumLength(ResumeParseConstants.EvidenceMaxLength);
        RuleFor(x => x.StartDate).Must(ResumeDates.IsValid);
        RuleFor(x => x.EndDate)
            .Must(ResumeDates.IsValid)
            .Must((experience, endDate) => ResumeDates.IsOrdered(experience.StartDate, endDate))
            .WithMessage("'{PropertyName}' must not be before the start date.");
        RuleFor(x => x.EndDate)
            .Null()
            .When(x => x.IsCurrent)
            .WithMessage("A current position has no end date.");

        RuleFor(x => x.Skills).NotNull();
        RuleFor(x => x.Skills.Count)
            .LessThanOrEqualTo(ResumeParseConstants.MaxExperienceSkillCount)
            .When(x => x.Skills is not null);
        RuleForEach(x => x.Skills)
            .NotEmpty()
            .MaximumLength(ResumeParseConstants.SkillNameMaxLength);
    }
}
