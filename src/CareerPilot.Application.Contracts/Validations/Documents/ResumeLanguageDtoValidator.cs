using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

public class ResumeLanguageDtoValidator : AbstractValidator<ResumeLanguageDto>
{
    public ResumeLanguageDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(ResumeParseConstants.LanguageNameMaxLength);
        RuleFor(x => x.Level).MaximumLength(ResumeParseConstants.LanguageLevelMaxLength);
        RuleFor(x => x.Evidence).MaximumLength(ResumeParseConstants.EvidenceMaxLength);
    }
}
