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
        public const string UserConsents = "user_consents";
        public const string IndividualProfileExperiences = "individual_profile_experiences";
        public const string IndividualProfileEducations = "individual_profile_educations";
        public const string IndividualProfileSkills = "individual_profile_skills";
        public const string IndividualProfileLanguages = "individual_profile_languages";
        public const string IndividualProfileCertifications = "individual_profile_certifications";
        public const string TextEmbeddings = "text_embeddings";
        public const string JobMatches = "job_matches";
        public const string CareerNotes = "career_notes";
        public const string InterviewPractices = "interview_practices";
        public const string Notifications = "notifications";
        public const string InterviewQuestions = "interview_questions";
        public const string Candidates = "candidates";
        public const string CandidateResumes = "candidate_resumes";
        public const string CandidateNotes = "candidate_notes";
        public const string PipelineEntries = "candidate_pipeline_entries";
        public const string PipelineStageChanges = "candidate_pipeline_stage_changes";
        public const string CandidateEvaluations = "candidate_evaluations";
        public const string CandidateFitScores = "candidate_fit_scores";
        public const string TalentAuditEntries = "talent_audit_entries";
    }

    /// <summary>pgvector: the extension, the column type and the approximate nearest-neighbour index of embeddings.</summary>
    public static class Vectors
    {
        public const string Extension = "vector";
        public const string IndexMethod = "hnsw";
        public const string CosineOperators = "vector_cosine_ops";
    }

    /// <summary>Partial index filters; written with the snake_case column names the model is mapped to.</summary>
    public static class Filters
    {
        public const string DefaultResumeDocument = "is_default = TRUE";
    }

    public static class Indexes
    {
        public const string UniqueDefaultResumeDocument = "ux_resume_documents_user_id_default";
        public const string TextEmbeddingVector = "ix_text_embeddings_vector";
    }
}
