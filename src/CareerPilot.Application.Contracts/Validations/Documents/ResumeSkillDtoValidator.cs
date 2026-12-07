using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

public class ResumeSkillDtoValidator : AbstractValidator<ResumeSkillDto>
{
    public ResumeSkillDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(ResumeParseConstants.SkillNameMaxLength);
        RuleFor(x => x.Category)
            .NotEmpty()
            .Must(category => ResumeParseConstants.SkillCategories.Contains(category))
            .WithMessage($"'{{PropertyName}}' must be one of: {string.Join(", ", ResumeParseConstants.SkillCategories)}.");
        RuleFor(x => x.Evidence).MaximumLength(ResumeParseConstants.EvidenceMaxLength);
        RuleFor(x => x.Confidence).InclusiveBetween(ResumeParseConstants.MinConfidence, ResumeParseConstants.MaxConfidence);
    }
}
