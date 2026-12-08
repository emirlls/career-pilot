using System;
using CareerPilot.Constants;
using CareerPilot.Dtos.CareerNotes;
using FluentValidation;

namespace CareerPilot.Validations.CareerNotes;

public class CareerNoteSaveDtoValidator : AbstractValidator<CareerNoteSaveDto>
{
    public CareerNoteSaveDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(CareerNoteConstants.TitleMaxLength);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(CareerNoteConstants.ContentMaxLength);
        RuleFor(x => x.JobId).NotEqual(Guid.Empty).When(x => x.JobId.HasValue);
    }
}
