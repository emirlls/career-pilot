using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

public class ResumeParseDraftUpdateDtoValidator : AbstractValidator<ResumeParseDraftUpdateDto>
{
    public ResumeParseDraftUpdateDtoValidator()
    {
        RuleFor(x => x.Result).NotNull().SetValidator(new ParsedResumeDtoValidator());
    }
}
