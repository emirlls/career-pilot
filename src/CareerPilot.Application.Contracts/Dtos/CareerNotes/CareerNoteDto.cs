using System;

namespace CareerPilot.Dtos.CareerNotes;

public record CareerNoteDto(
    Guid Id,
    Guid? JobId,
    string Title,
    string Content,
    DateTime CreationTime,
    DateTime? LastModificationTime
);
