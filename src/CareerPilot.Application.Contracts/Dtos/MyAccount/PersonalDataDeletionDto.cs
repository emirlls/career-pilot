namespace CareerPilot.Dtos.MyAccount;

/// <summary>What was removed; the account itself is deactivated and can no longer sign in.</summary>
public record PersonalDataDeletionDto(
    int ResumeDocuments,
    bool Profile,
    int PersonalJobs,
    int JobApplications,
    int AiTasks,
    int Consents
);
