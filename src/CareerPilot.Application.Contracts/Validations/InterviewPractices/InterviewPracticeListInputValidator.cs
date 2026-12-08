using System;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.InterviewPractices;

public class InterviewPracticeListInputValidator : PagedListInputValidator<InterviewPracticeListInput>
{
    public InterviewPracticeListInputValidator()
    {
        RuleFor(x => x.JobId).NotEqual(Guid.Empty).When(x => x.JobId.HasValue);
    }
}
