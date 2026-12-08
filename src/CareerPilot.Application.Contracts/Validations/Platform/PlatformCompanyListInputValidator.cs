using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.Platform;

public class PlatformCompanyListInputValidator : PagedListInputValidator<PlatformCompanyListInput>
{
    public PlatformCompanyListInputValidator()
    {
        RuleFor(x => x.Filter).MaximumLength(PlatformConstants.FilterMaxLength);
    }
}
