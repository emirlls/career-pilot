using CareerPilot.Constants;
using CareerPilot.Dtos.Companies;
using FluentValidation;

namespace CareerPilot.Validations.Companies;

public class CompanyInvitationCreateDtoValidator : AbstractValidator<CompanyInvitationCreateDto>
{
    public CompanyInvitationCreateDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(CompanyInvitationConstants.EmailMaxLength);
        RuleFor(x => x.Role).IsInEnum();
        RuleFor(x => x.ValidityHours)
            .InclusiveBetween(CompanyInvitationConstants.MinValidityHours, CompanyInvitationConstants.MaxValidityHours)
            .When(x => x.ValidityHours.HasValue);
    }
}
