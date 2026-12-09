namespace CareerPilot.Models.MyAccount;

/// <summary>How many records of each kind were removed for the user.</summary>
public record PersonalDataDeletionSummary(
    int ResumeDocuments,
    int JobMatches,
    bool Profile,
    int PersonalJobs,
    int JobApplications,
    int CareerNotes,
    int InterviewPractices,
    int AiTasks,
    int Consents,
    bool ProfilePhoto,
    int Notifications
);
