using CareerPilot.Constants;
using CareerPilot.Dtos.JobApplications;
using FluentValidation;

namespace CareerPilot.Validations.JobApplications;

public class JobApplicationStageChangeDtoValidator : AbstractValidator<JobApplicationStageChangeDto>
{
    public JobApplicationStageChangeDtoValidator()
    {
        RuleFor(x => x.Stage).IsInEnum();
        RuleFor(x => x.Note).MaximumLength(JobApplicationConstants.NotesMaxLength);
    }
}
