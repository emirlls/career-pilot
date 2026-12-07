namespace CareerPilot.Constants;

/// <summary>Business error codes. Each code maps to a key in the CareerPilot localization resource.</summary>
public static class ExceptionCodes
{
    private const string Prefix = "CareerPilot:";

    public static class Profile
    {
        private const string CodePrefix = Prefix + "Profile:";
        public const string NotFound = CodePrefix + "001";
    }

    public static class CompanyInvitation
    {
        private const string CodePrefix = Prefix + "CompanyInvitation:";
        public const string InvalidExpiry = CodePrefix + "001";
        public const string EmailMismatch = CodePrefix + "002";
        public const string Revoked = CodePrefix + "003";
        public const string AlreadyAccepted = CodePrefix + "004";
        public const string Expired = CodePrefix + "005";
        public const string NotFound = CodePrefix + "006";
        public const string TenantRequired = CodePrefix + "007";
        public const string VerifiedUserEmailRequired = CodePrefix + "008";
        public const string TenantNotFound = CodePrefix + "009";
    }

    public static class CompanyMembership
    {
        private const string CodePrefix = Prefix + "CompanyMembership:";
        public const string InvalidRole = CodePrefix + "001";
        public const string AlreadyActive = CodePrefix + "002";
        public const string OwnerRequired = CodePrefix + "003";
    }

    public static class AiTask
    {
        private const string CodePrefix = Prefix + "AiTask:";
        public const string NotFound = CodePrefix + "001";
        public const string InvalidState = CodePrefix + "002";
        public const string InvalidInput = CodePrefix + "003";
    }

    public static class LocalAiService
    {
        private const string CodePrefix = Prefix + "LocalAiService:";
        public const string Unavailable = CodePrefix + "001";
        public const string InvalidResponse = CodePrefix + "002";
    }

    public static class ResumeDocument
    {
        private const string CodePrefix = Prefix + "ResumeDocument:";
        public const string InvalidFile = CodePrefix + "001";
        public const string NotFound = CodePrefix + "002";
    }

    public static class ResumeParse
    {
        private const string CodePrefix = Prefix + "ResumeParse:";
        public const string NotFound = CodePrefix + "001";
        public const string InvalidState = CodePrefix + "002";
        public const string InvalidDraft = CodePrefix + "003";
        public const string ProcessingFailed = CodePrefix + "004";
    }

    public static class Job
    {
        private const string CodePrefix = Prefix + "Job:";
        public const string NotFound = CodePrefix + "001";
        public const string InvalidInput = CodePrefix + "002";
        public const string InvalidState = CodePrefix + "003";
        public const string TenantRequired = CodePrefix + "004";
    }

    public static class JobApplication
    {
        private const string CodePrefix = Prefix + "JobApplication:";
        public const string NotFound = CodePrefix + "001";
        public const string InvalidInput = CodePrefix + "002";
        public const string InvalidStage = CodePrefix + "003";
        public const string JobNotFound = CodePrefix + "004";
    }
}

public static class DocumentConstants
{
    public const long MaxResumeSizeInBytes = 10 * 1024 * 1024;
    public const string PdfContentType = "application/pdf";
    public const string DocxContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
}

public static class ExceptionDataKeys
{
    public const string Parameter = "Parameter";
}
