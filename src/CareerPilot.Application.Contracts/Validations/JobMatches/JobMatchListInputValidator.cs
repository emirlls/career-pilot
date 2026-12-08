using System;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.JobMatches;

public class JobMatchListInputValidator : PagedListInputValidator<JobMatchListInput>
{
    public JobMatchListInputValidator()
    {
        RuleFor(x => x.JobId).NotEqual(Guid.Empty).When(x => x.JobId.HasValue);
        RuleFor(x => x.ResumeDocumentId).NotEqual(Guid.Empty).When(x => x.ResumeDocumentId.HasValue);
    }
}
