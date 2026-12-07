using System.Collections.Generic;

namespace CareerPilot.Constants;

public static class ResumeParseConstants
{
    public const int ParsedResultJsonMaxLength = 128_000;
    public const int ModelNameMaxLength = 128;
    public const int PromptVersionMaxLength = 64;
    public const int FailureCodeMaxLength = 128;
    public const int StatusMaxLength = 24;
    public const int AppliedFieldsJsonMaxLength = 1000;
    public const int ExtractedTextBlobNameMaxLength = 100;
    public const string ExtractedTextBlobPrefix = "extracted-";
    public const string EmptyJsonArray = "[]";

    public const int MaxAttemptCount = 3;
    public const int StaleProcessingMinutes = 30;
    public const int WorkerPeriodMilliseconds = 5_000;
    public const int WorkerBatchSize = 3;
    public const string WorkerLockName = "CareerPilot:ResumeParseProcessingWorker";

    /// <summary>Request body limit of the draft update endpoint.</summary>
    public const int DraftRequestSizeLimitInBytes = 1_048_576;

    public const int FullNameMaxLength = 200;
    public const int HeadlineMaxLength = 300;
    public const int SummaryMaxLength = 4_000;
    public const int LocationMaxLength = 200;
    public const int MaxExperienceCount = 100;
    public const int MaxEducationCount = 100;
    public const int MaxSkillCount = 100;
    public const int MaxLanguageCount = 50;
    public const int MaxCertificationCount = 100;
    public const int MaxExperienceSkillCount = 50;
    public const int CompanyMaxLength = 200;
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 4_000;
    public const int EvidenceMaxLength = 1_000;
    public const int SkillNameMaxLength = 100;
    public const int InstitutionMaxLength = 200;
    public const int DegreeMaxLength = 200;
    public const int FieldMaxLength = 200;
    public const int LanguageNameMaxLength = 100;
    public const int LanguageLevelMaxLength = 100;
    public const int CertificationMaxLength = 500;
    public const double MinConfidence = 0;
    public const double MaxConfidence = 1;

    /// <summary>Resume dates are <c>YYYY</c> or <c>YYYY-MM</c>.</summary>
    public const string DatePattern = @"^\d{4}(-(0[1-9]|1[0-2]))?$";
    public const int YearOnlyDateLength = 4;
    public const string YearStartMonthSuffix = "-01";
    public const string YearEndMonthSuffix = "-12";

    public static IReadOnlyList<string> SkillCategories { get; } = ["technical", "language", "tool", "other"];
}
