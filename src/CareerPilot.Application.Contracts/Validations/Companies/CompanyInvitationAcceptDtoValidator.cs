using CareerPilot.Constants;
using CareerPilot.Dtos.Companies;
using FluentValidation;

namespace CareerPilot.Validations.Companies;

public class CompanyInvitationAcceptDtoValidator : AbstractValidator<CompanyInvitationAcceptDto>
{
    /// <summary>Invitation tokens are base64url without padding.</summary>
    private const string TokenPattern = "^[A-Za-z0-9_-]+$";

    public CompanyInvitationAcceptDtoValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .Length(CompanyInvitationConstants.TokenMinLength, CompanyInvitationConstants.TokenMaxLength)
            .Matches(TokenPattern);
    }
}
