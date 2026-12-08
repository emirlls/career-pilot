using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

public class ResumeParseApproveDtoValidator : AbstractValidator<ResumeParseApproveDto>
{
    public ResumeParseApproveDtoValidator()
    {
        RuleFor(x => x.SkillNames!.Count)
            .LessThanOrEqualTo(ResumeParseConstants.MaxSkillCount)
            .When(x => x.SkillNames is not null);
        RuleForEach(x => x.SkillNames)
            .NotEmpty()
            .MaximumLength(ResumeParseConstants.SkillNameMaxLength);
    }
}
