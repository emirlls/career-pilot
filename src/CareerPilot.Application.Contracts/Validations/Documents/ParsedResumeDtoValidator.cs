using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

public class ParsedResumeDtoValidator : AbstractValidator<ParsedResumeDto>
{
    public ParsedResumeDtoValidator()
    {
        RuleFor(x => x.FullName).MaximumLength(ResumeParseConstants.FullNameMaxLength);
        RuleFor(x => x.Headline).MaximumLength(ResumeParseConstants.HeadlineMaxLength);
        RuleFor(x => x.Summary).MaximumLength(ResumeParseConstants.SummaryMaxLength);
        RuleFor(x => x.Location).MaximumLength(ResumeParseConstants.LocationMaxLength);

        RuleFor(x => x.Experiences).NotNull();
        RuleFor(x => x.Experiences.Count)
            .LessThanOrEqualTo(ResumeParseConstants.MaxExperienceCount)
            .When(x => x.Experiences is not null);
        RuleForEach(x => x.Experiences).NotNull().SetValidator(new ResumeExperienceDtoValidator());

        RuleFor(x => x.Education).NotNull();
        RuleFor(x => x.Education.Count)
            .LessThanOrEqualTo(ResumeParseConstants.MaxEducationCount)
            .When(x => x.Education is not null);
        RuleForEach(x => x.Education).NotNull().SetValidator(new ResumeEducationDtoValidator());

        RuleFor(x => x.Skills).NotNull();
        RuleFor(x => x.Skills.Count)
            .LessThanOrEqualTo(ResumeParseConstants.MaxSkillCount)
            .When(x => x.Skills is not null);
        RuleForEach(x => x.Skills).NotNull().SetValidator(new ResumeSkillDtoValidator());

        RuleFor(x => x.Languages).NotNull();
        RuleFor(x => x.Languages.Count)
            .LessThanOrEqualTo(ResumeParseConstants.MaxLanguageCount)
            .When(x => x.Languages is not null);
        RuleForEach(x => x.Languages).NotNull().SetValidator(new ResumeLanguageDtoValidator());

        RuleFor(x => x.Certifications).NotNull();
        RuleFor(x => x.Certifications.Count)
            .LessThanOrEqualTo(ResumeParseConstants.MaxCertificationCount)
            .When(x => x.Certifications is not null);
        RuleForEach(x => x.Certifications)
            .NotEmpty()
            .MaximumLength(ResumeParseConstants.CertificationMaxLength);
    }
}
