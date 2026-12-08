using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using FluentValidation;

namespace CareerPilot.Validations.Candidates;

public class CandidateNoteSaveDtoValidator : AbstractValidator<CandidateNoteSaveDto>
{
    public CandidateNoteSaveDtoValidator()
    {
        RuleFor(x => x.Content).NotEmpty().MaximumLength(TalentConstants.NoteContentMaxLength);
    }
}
