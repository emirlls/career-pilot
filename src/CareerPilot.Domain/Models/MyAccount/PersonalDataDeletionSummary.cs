namespace CareerPilot.Models.MyAccount;

/// <summary>How many records of each kind were removed for the user.</summary>
public record PersonalDataDeletionSummary(
    int ResumeDocuments,
    bool Profile,
    int PersonalJobs,
    int JobApplications,
    int AiTasks,
    int Consents
);
