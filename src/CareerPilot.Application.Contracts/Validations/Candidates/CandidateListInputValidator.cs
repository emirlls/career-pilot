using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.Candidates;

public class CandidateListInputValidator : PagedListInputValidator<CandidateListInput>
{
    public CandidateListInputValidator()
    {
        RuleFor(x => x.Filter).MaximumLength(TalentConstants.FullNameMaxLength);
        RuleFor(x => x.Tag).MaximumLength(TalentConstants.TagMaxLength);
        RuleFor(x => x.Status).IsInEnum();
    }
}
