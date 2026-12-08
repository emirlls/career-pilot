using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using FluentValidation;

namespace CareerPilot.Validations.Candidates;

public class CandidateSaveDtoValidator : AbstractValidator<CandidateSaveDto>
{
    public CandidateSaveDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(TalentConstants.FullNameMaxLength);
        RuleFor(x => x.Email).EmailAddress().MaximumLength(TalentConstants.EmailMaxLength).When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Phone).MaximumLength(TalentConstants.PhoneMaxLength);
        RuleFor(x => x.Location).MaximumLength(TalentConstants.LocationMaxLength);
        RuleFor(x => x.Headline).MaximumLength(TalentConstants.HeadlineMaxLength);
        RuleFor(x => x.Source).IsInEnum();
        RuleFor(x => x.SourceDetail).MaximumLength(TalentConstants.SourceDetailMaxLength);
        RuleFor(x => x.Tags!.Count).LessThanOrEqualTo(TalentConstants.MaxTags).When(x => x.Tags is not null);
        RuleForEach(x => x.Tags).NotEmpty().MaximumLength(TalentConstants.TagMaxLength);
    }
}
