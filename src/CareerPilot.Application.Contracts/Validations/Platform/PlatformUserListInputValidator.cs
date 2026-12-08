using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.Platform;

public class PlatformUserListInputValidator : PagedListInputValidator<PlatformUserListInput>
{
    public PlatformUserListInputValidator()
    {
        RuleFor(x => x.Filter).MaximumLength(PlatformConstants.FilterMaxLength);
    }
}
