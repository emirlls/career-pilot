using CareerPilot.Constants;
using CareerPilot.Dtos.TalentPipeline;
using FluentValidation;

namespace CareerPilot.Validations.TalentPipeline;

public class PipelineStageUpdateDtoValidator : AbstractValidator<PipelineStageUpdateDto>
{
    public PipelineStageUpdateDtoValidator()
    {
        RuleFor(x => x.Stage).IsInEnum();
        RuleFor(x => x.Note).MaximumLength(TalentConstants.StageNoteMaxLength);
    }
}
