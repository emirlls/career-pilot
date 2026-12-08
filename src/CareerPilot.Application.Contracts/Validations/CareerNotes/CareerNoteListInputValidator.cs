using System;
using CareerPilot.Constants;
using CareerPilot.Dtos.CareerNotes;
using CareerPilot.Validations.Common;
using FluentValidation;

namespace CareerPilot.Validations.CareerNotes;

public class CareerNoteListInputValidator : PagedListInputValidator<CareerNoteListInput>
{
    public CareerNoteListInputValidator()
    {
        RuleFor(x => x.JobId).NotEqual(Guid.Empty).When(x => x.JobId.HasValue);
        RuleFor(x => x.Filter).MaximumLength(CareerNoteConstants.TitleMaxLength);
    }
}
