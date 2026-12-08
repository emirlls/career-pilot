using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.Platform;

public class PlatformCandidateListInputValidator : PagedListInputValidator<PlatformCandidateListInput>
{
    public PlatformCandidateListInputValidator()
    {
        RuleFor(x => x.Filter).MaximumLength(PlatformConstants.FilterMaxLength);
        RuleFor(x => x.TenantId).NotEmpty().When(x => x.TenantId.HasValue);
    }
}
