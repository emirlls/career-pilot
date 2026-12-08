using System;
using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.CareerNotes;

public class CareerNoteListInput : PagedListInput
{
    public Guid? JobId { get; set; }

    /// <summary>Text searched in the title and content.</summary>
    public string? Filter { get; set; }
}
