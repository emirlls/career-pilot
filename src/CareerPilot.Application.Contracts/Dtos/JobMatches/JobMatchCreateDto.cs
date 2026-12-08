using System;

namespace CareerPilot.Dtos.JobMatches;

/// <param name="ResumeDocumentId">The resume to compare; the user's default resume when empty.</param>
public record JobMatchCreateDto(Guid? ResumeDocumentId = null);
