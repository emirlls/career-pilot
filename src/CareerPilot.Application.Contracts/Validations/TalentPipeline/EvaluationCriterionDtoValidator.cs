using CareerPilot.Constants;
using CareerPilot.Dtos.TalentPipeline;
using FluentValidation;

namespace CareerPilot.Validations.TalentPipeline;

public class EvaluationCriterionDtoValidator : AbstractValidator<EvaluationCriterionDto>
{
    public EvaluationCriterionDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(TalentConstants.CriterionNameMaxLength);
        RuleFor(x => x.Rating).InclusiveBetween(TalentConstants.MinRating, TalentConstants.MaxRating);
        RuleFor(x => x.Comment).MaximumLength(TalentConstants.CriterionCommentMaxLength);
    }
}
