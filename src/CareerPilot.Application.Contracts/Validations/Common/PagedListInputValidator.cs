using CareerPilot.Constants;
using CareerPilot.Dtos.Common;
using FluentValidation;

namespace CareerPilot.Validations.Common;

public abstract class PagedListInputValidator<TInput> : AbstractValidator<TInput>
    where TInput : PagedListInput
{
    protected PagedListInputValidator()
    {
        RuleFor(x => x.SkipCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxResultCount).InclusiveBetween(1, PagingConstants.MaxPageSize);
    }
}
