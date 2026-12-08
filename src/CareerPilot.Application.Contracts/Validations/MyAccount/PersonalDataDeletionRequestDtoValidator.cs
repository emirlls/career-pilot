using CareerPilot.Constants;
using CareerPilot.Dtos.MyAccount;
using FluentValidation;

namespace CareerPilot.Validations.MyAccount;

public class PersonalDataDeletionRequestDtoValidator : AbstractValidator<PersonalDataDeletionRequestDto>
{
    public PersonalDataDeletionRequestDtoValidator()
    {
        RuleFor(x => x.Confirmation)
            .NotEmpty()
            .MaximumLength(MyAccountConstants.ConfirmationMaxLength)
            .Equal(MyAccountConstants.DeletionConfirmation);
    }
}
