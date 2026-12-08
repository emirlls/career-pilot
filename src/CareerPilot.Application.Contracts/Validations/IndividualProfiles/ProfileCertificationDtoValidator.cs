using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Validations.Documents;
using FluentValidation;

namespace CareerPilot.Validations.IndividualProfiles;

public class ProfileCertificationDtoValidator : AbstractValidator<ProfileCertificationDto>
{
    public ProfileCertificationDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(IndividualProfileConstants.CertificationNameMaxLength);
        RuleFor(x => x.Issuer).MaximumLength(IndividualProfileConstants.CertificationIssuerMaxLength);
        RuleFor(x => x.IssueDate).Must(ResumeDates.IsValid);
    }
}
