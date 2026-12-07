using CareerPilot.Constants;
using CareerPilot.Dtos.Companies;
using FluentValidation;

namespace CareerPilot.Validations.Companies;

public class CompanyOwnerInvitationCreateDtoValidator : AbstractValidator<CompanyOwnerInvitationCreateDto>
{
    public CompanyOwnerInvitationCreateDtoValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(CompanyInvitationConstants.EmailMaxLength);
        RuleFor(x => x.ValidityHours)
            .InclusiveBetween(CompanyInvitationConstants.MinValidityHours, CompanyInvitationConstants.MaxValidityHours)
            .When(x => x.ValidityHours.HasValue);
    }
}
