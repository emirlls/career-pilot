using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using FluentValidation;

namespace CareerPilot.Validations.Platform;

public class PlatformCompanyCreateDtoValidator : AbstractValidator<PlatformCompanyCreateDto>
{
    public PlatformCompanyCreateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(PlatformConstants.CompanyNameMaxLength);
        RuleFor(x => x.OwnerEmail)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(CompanyInvitationConstants.EmailMaxLength);
        RuleFor(x => x.ValidityHours)
            .InclusiveBetween(CompanyInvitationConstants.MinValidityHours, CompanyInvitationConstants.MaxValidityHours)
            .When(x => x.ValidityHours.HasValue);
    }
}
