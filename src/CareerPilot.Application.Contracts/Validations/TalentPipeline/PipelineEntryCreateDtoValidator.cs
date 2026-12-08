using System;
using CareerPilot.Constants;
using CareerPilot.Dtos.TalentPipeline;
using FluentValidation;

namespace CareerPilot.Validations.TalentPipeline;

public class PipelineEntryCreateDtoValidator : AbstractValidator<PipelineEntryCreateDto>
{
    public PipelineEntryCreateDtoValidator()
    {
        RuleFor(x => x.CandidateId).NotEqual(Guid.Empty);
        RuleFor(x => x.JobId).NotEqual(Guid.Empty);
        RuleFor(x => x.Stage).IsInEnum();
        RuleFor(x => x.Note).MaximumLength(TalentConstants.StageNoteMaxLength);
    }
}
