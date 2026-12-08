using CareerPilot.Constants;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.TalentSearch;

public class TalentJobSearchDtoValidator : PagedListInputValidator<TalentJobSearchDto>
{
    public TalentJobSearchDtoValidator()
    {
        RuleFor(x => x.MaxResultCount).LessThanOrEqualTo(TalentConstants.MaxSearchPageSize);
        RuleFor(x => x.Tag).MaximumLength(TalentConstants.TagMaxLength);
    }
}
