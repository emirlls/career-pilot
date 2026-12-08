using CareerPilot.Dtos.JobMatches;
using FluentValidation;

namespace CareerPilot.Validations.JobMatches;

public class JobMatchCreateDtoValidator : AbstractValidator<JobMatchCreateDto>
{
    public JobMatchCreateDtoValidator()
    {
        RuleFor(x => x.ResumeDocumentId).NotEqual(System.Guid.Empty).When(x => x.ResumeDocumentId.HasValue);
    }
}
