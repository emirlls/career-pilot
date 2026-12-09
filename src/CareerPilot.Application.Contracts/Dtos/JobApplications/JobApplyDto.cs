using System;

namespace CareerPilot.Dtos.JobApplications;

/// <param name="ResumeDocumentId">One of the user's resumes with an approved analysis; its file is copied to the company.</param>
/// <param name="ShareResume">
/// The user's explicit agreement that a copy of the resume goes to the company and stays with it, even if the user
/// later deletes their account or personal data.
/// </param>
public record JobApplyDto(Guid ResumeDocumentId, bool ShareResume);
