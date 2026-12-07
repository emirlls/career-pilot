namespace CareerPilot.Constants;

public static class DatabaseConstants
{
    public const string ConnectionStringName = "Default";
    public const string SchemaName = "career_pilot";
    public const string MigrationHistoryTable = "__ef_migrations_history";

    /// <summary>Unbounded PostgreSQL text column, used for JSON documents and long free text.</summary>
    public const string TextColumnType = "text";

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
        public const string JobApplicationStageHistories = "job_application_stage_histories";
    }
}
