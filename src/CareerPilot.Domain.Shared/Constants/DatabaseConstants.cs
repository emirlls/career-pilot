namespace CareerPilot.Constants;

public static class DatabaseConstants
{
    public const string SchemaName = "career_pilot";
    public const string MigrationsHistory = "__ef_migrations_history";

    public static class Tables
    {
        public const string IndividualProfiles = "individual_profiles";
        public const string CompanyMemberships = "company_memberships";
        public const string CompanyInvitations = "company_invitations";
        public const string AiTasks = "ai_tasks";
        public const string ResumeDocuments = "resume_documents";
        public const string ResumeParses = "resume_parses";
        public const string Jobs = "jobs";
        public const string JobApplications = "job_applications";
        public const string ApplicationStageHistories = "application_stage_histories";
    }
}
