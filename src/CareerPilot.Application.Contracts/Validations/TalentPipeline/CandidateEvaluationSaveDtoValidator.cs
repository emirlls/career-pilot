using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Dtos.TalentPipeline;
using FluentValidation;

namespace CareerPilot.Validations.TalentPipeline;

public class CandidateEvaluationSaveDtoValidator : AbstractValidator<CandidateEvaluationSaveDto>
{
    public CandidateEvaluationSaveDtoValidator()
    {
        RuleFor(x => x.Recommendation).IsInEnum();
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(TalentConstants.EvaluationSummaryMaxLength);
        RuleFor(x => x.Criteria!.Count).LessThanOrEqualTo(TalentConstants.MaxEvaluationCriteria).When(x => x.Criteria is not null);
        RuleForEach(x => x.Criteria).NotNull().SetValidator(new EvaluationCriterionDtoValidator());
        RuleFor(x => x.Criteria)
            .Must(c => c!.Where(i => i?.Name is not null).Select(i => i.Name.Trim().ToUpperInvariant()).Distinct().Count() == c!.Count)
            .When(x => x.Criteria is not null)
            .WithMessage("Criterion names must be unique.");
    }
}
