using CareerPilot.Dtos.CareerNotes;
using CareerPilot.Entities.CareerNotes;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.CareerNotes;

public class CareerNoteMapper : ITransientDependency
{
    public CareerNoteDto ToDto(CareerNote note)
    {
        return new CareerNoteDto(note.Id, note.JobId, note.Title, note.Content, note.CreationTime, note.LastModificationTime);
    }
}
