using System;

namespace CareerPilot.Dtos.Candidates;

/// <param name="AuthorUserId">Who wrote the note; only they can change or delete it.</param>
/// <param name="LastEditedByUserId">Who changed it last (the author), when it was changed.</param>
public record CandidateNoteDto(
    Guid Id,
    Guid CandidateId,
    Guid AuthorUserId,
    string Content,
    DateTime CreationTime,
    DateTime? LastModificationTime,
    Guid? LastEditedByUserId
);
