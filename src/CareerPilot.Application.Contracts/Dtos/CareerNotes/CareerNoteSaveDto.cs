using System;

namespace CareerPilot.Dtos.CareerNotes;

/// <param name="JobId">Optional: one of the user's saved personal jobs the note is about.</param>
public record CareerNoteSaveDto(string Title, string Content, Guid? JobId);
