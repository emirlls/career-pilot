namespace CareerPilot.Constants;

/// <summary>Limits of TalentMatch: company candidates, their resume copies, notes, pipeline and evaluations.</summary>
public static class TalentConstants
{
    public const string ContainerName = "candidate-documents";
    public const string ExtractedTextBlobPrefix = "extracted-";

    public const int FullNameMaxLength = 200;
    public const int EmailMaxLength = 256;
    public const int PhoneMaxLength = 32;
    public const int LocationMaxLength = 200;
    public const int HeadlineMaxLength = 300;
    public const int SourceDetailMaxLength = 200;
    public const int MaxTags = 20;
    public const int TagMaxLength = 50;
    public const int TagsJsonMaxLength = 2_000;
    public const int StatusMaxLength = 24;

    public const int NoteContentMaxLength = 4_000;
    public const int StageNoteMaxLength = 1_000;

    public const int EvaluationSummaryMaxLength = 4_000;
    public const int MaxEvaluationCriteria = 10;
    public const int CriterionNameMaxLength = 100;
    public const int CriterionCommentMaxLength = 1_000;
    public const int MinRating = 1;
    public const int MaxRating = 5;
    public const int CriteriaJsonMaxLength = 16_000;

    /// <summary>A stored fit score: the explained comparison and what limits it, as JSON.</summary>
    public const int FitScoreResultJsonMaxLength = JobMatchConstants.ResultJsonMaxLength;

    public const int AuditDetailsMaxLength = 1_000;
    public const int AuditActionMaxLength = 32;

    /// <summary>Candidate resume parsing and indexing queues.</summary>
    public const int MaxAttemptCount = 3;
    public const int StaleProcessingMinutes = 30;
    public const int WorkerPeriodMilliseconds = 5_000;
    public const int WorkerBatchSize = 3;
    public const string WorkerLockName = "CareerPilot:CandidateProcessingWorker";

    /// <summary>A search compares at most this many candidates (most recently changed first) and says when it stopped.</summary>
    public const int MaxSearchedCandidates = 500;
    public const int DefaultSearchPageSize = 20;
    public const int MaxSearchPageSize = 50;
    public const int SearchTextMaxLength = 1_000;
    public const int MaxSearchSkills = 30;
    public const int MaxSearchLanguages = 10;

    /// <summary>Cosine similarity a passage needs to count as evidence for the free-text search; not yet calibrated.</summary>
    public const double TextRelevanceThreshold = 0.35;

    /// <summary>Share of the search words a passage needs when only words can be compared.</summary>
    public const double LexicalRelevanceThreshold = 0.25;

    public const string SearchJobTitle = "search";

    /// <summary>A search waits this long for the embedding model, then falls back to words and says so.</summary>
    public const int SearchEmbeddingTimeoutSeconds = 20;

    /// <summary>Stored vectors are read for this many resumes at a time, so a search's memory stays bounded.</summary>
    public const int SearchVectorBatchSize = 25;

    /// <summary>Below this share of evaluable requirement weight a result is flagged as weakly supported.</summary>
    public const double LowCoverageThreshold = 0.5;

    /// <summary>Index failure code of a version replaced by a newer approved one before it was indexed.</summary>
    public const string SupersededFailureCode = "Superseded";

    /// <summary>What limits one search result; the UI explains each code.</summary>
    public static class Uncertainties
    {
        public const string NoApprovedResume = "NoApprovedResume";
        public const string NotIndexed = "NotIndexed";
        public const string SemanticUnavailable = "SemanticUnavailable";
        public const string UnknownRequirements = "UnknownRequirements";
        public const string LowCoverage = "LowCoverage";
        public const string LexicalOnly = "LexicalOnly";
    }
}
