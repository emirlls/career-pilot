using CareerPilot.Dtos.TalentPipeline;
using FluentValidation;

namespace CareerPilot.Validations.TalentPipeline;

public class PipelineEntryListInputValidator : AbstractValidator<PipelineEntryListInput>
{
    public PipelineEntryListInputValidator()
    {
        RuleFor(x => x.Stage).IsInEnum();
    }
}
