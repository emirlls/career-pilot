using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

public class ResumeEducationDtoValidator : AbstractValidator<ResumeEducationDto>
{
    public ResumeEducationDtoValidator()
    {
        RuleFor(x => x.Institution).MaximumLength(ResumeParseConstants.InstitutionMaxLength);
        RuleFor(x => x.Degree).MaximumLength(ResumeParseConstants.DegreeMaxLength);
        RuleFor(x => x.Field).MaximumLength(ResumeParseConstants.FieldMaxLength);
        RuleFor(x => x.Evidence).MaximumLength(ResumeParseConstants.EvidenceMaxLength);
        RuleFor(x => x.StartDate).Must(ResumeDates.IsValid);
        RuleFor(x => x.EndDate)
            .Must(ResumeDates.IsValid)
            .Must((education, endDate) => ResumeDates.IsOrdered(education.StartDate, endDate))
            .WithMessage("'{PropertyName}' must not be before the start date.");
    }
}
