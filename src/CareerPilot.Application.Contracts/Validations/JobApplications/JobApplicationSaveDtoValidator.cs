using System;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.JobApplications;

public class JobApplicationSaveDtoValidator : AbstractValidator<JobApplicationSaveDto>
{
    public JobApplicationSaveDtoValidator()
    {
        RuleFor(x => x.JobId)
            .NotEqual(Guid.Empty)
            .When(x => x.JobId.HasValue);
        RuleFor(x => x.Position)
            .NotEmpty()
            .MaximumLength(JobApplicationConstants.PositionMaxLength);
        RuleFor(x => x.CompanyName)
            .NotEmpty()
            .MaximumLength(JobApplicationConstants.CompanyNameMaxLength);
        RuleFor(x => x.Source).MaximumLength(JobApplicationConstants.SourceMaxLength);
        RuleFor(x => x.JobUrl)
            .MaximumLength(JobApplicationConstants.JobUrlMaxLength)
            .HttpUrl();
        RuleFor(x => x.Notes).MaximumLength(JobApplicationConstants.NotesMaxLength);

        RuleFor(x => x.AppliedAt)
            .Must(appliedAt => appliedAt <= DateTime.UtcNow.AddDays(JobApplicationConstants.MaxAppliedAtFutureDays))
            .When(x => x.AppliedAt.HasValue)
            .WithMessage("'{PropertyName}' cannot be in the future.");
        RuleFor(x => x.FollowUpAt)
            .Must(followUpAt => followUpAt >= DateTime.UtcNow.AddYears(-JobApplicationConstants.MaxFollowUpPastYears))
            .When(x => x.FollowUpAt.HasValue)
            .WithMessage("'{PropertyName}' is too far in the past.");
    }
}
