using CareerPilot.Constants;
using CareerPilot.Dtos.MyAccount;
using FluentValidation;

namespace CareerPilot.Validations.MyAccount;

public class ConsentAcceptDtoValidator : AbstractValidator<ConsentAcceptDto>
{
    public ConsentAcceptDtoValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Version)
            .NotEmpty()
            .MaximumLength(ConsentConstants.VersionMaxLength);
    }
}
