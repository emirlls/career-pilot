namespace CareerPilot.Constants;

/// <summary>
/// Business exception codes. Each code is also the localization key in <c>Localization/CareerPilot/*.json</c>.
/// </summary>
public static class ExceptionCodes
{
    private const string Prefix = "CareerPilot:";

    public static class IndividualProfile
    {
        private const string CodePrefix = $"{Prefix}IndividualProfile:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidDetails = $"{CodePrefix}002";
    }

    public static class CompanyInvitation
    {
        private const string CodePrefix = $"{Prefix}CompanyInvitation:";
        public const string InvalidExpiry = $"{CodePrefix}001";
        public const string EmailMismatch = $"{CodePrefix}002";
        public const string Revoked = $"{CodePrefix}003";
        public const string AlreadyAccepted = $"{CodePrefix}004";
        public const string Expired = $"{CodePrefix}005";
        public const string NotFound = $"{CodePrefix}006";
        public const string TenantRequired = $"{CodePrefix}007";
        public const string VerifiedUserEmailRequired = $"{CodePrefix}008";
        public const string TenantNotFound = $"{CodePrefix}009";
    }

    public static class CompanyMembership
    {
        private const string CodePrefix = $"{Prefix}CompanyMembership:";
        public const string InvalidRole = $"{CodePrefix}001";
        public const string AlreadyActive = $"{CodePrefix}002";
        public const string OwnerRequired = $"{CodePrefix}003";
        public const string MembershipRequired = $"{CodePrefix}004";
    }

    public static class AiTask
    {
        private const string CodePrefix = $"{Prefix}AiTask:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidState = $"{CodePrefix}002";
        public const string InvalidInput = $"{CodePrefix}003";
    }

    public static class LocalAiService
    {
        private const string CodePrefix = $"{Prefix}LocalAiService:";
        public const string Unavailable = $"{CodePrefix}001";
        public const string InvalidResponse = $"{CodePrefix}002";
        public const string Timeout = $"{CodePrefix}003";
        public const string UnprocessableDocument = $"{CodePrefix}004";
    }

    public static class ResumeDocument
    {
        private const string CodePrefix = $"{Prefix}ResumeDocument:";
        public const string NotFound = $"{CodePrefix}001";
        public const string Empty = $"{CodePrefix}002";
        public const string TooLarge = $"{CodePrefix}003";
        public const string UnsupportedFormat = $"{CodePrefix}004";
        public const string InvalidFileName = $"{CodePrefix}005";
    }

    public static class ResumeParse
    {
        private const string CodePrefix = $"{Prefix}ResumeParse:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidState = $"{CodePrefix}002";
        public const string InvalidDraft = $"{CodePrefix}003";
        public const string ProcessingFailed = $"{CodePrefix}004";
    }

    public static class Job
    {
        private const string CodePrefix = $"{Prefix}Job:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidInput = $"{CodePrefix}002";
        public const string InvalidState = $"{CodePrefix}003";
        public const string TenantRequired = $"{CodePrefix}004";
        public const string ClosingDatePassed = $"{CodePrefix}005";
    }

    public static class JobApplication
    {
        private const string CodePrefix = $"{Prefix}JobApplication:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidInput = $"{CodePrefix}002";
        public const string InvalidStage = $"{CodePrefix}003";
        public const string JobNotFound = $"{CodePrefix}004";
        public const string AlreadyApplied = $"{CodePrefix}005";
        public const string ResumeSharingConsentRequired = $"{CodePrefix}006";
        public const string ApprovedResumeRequired = $"{CodePrefix}007";
    }

    public static class Consent
    {
        private const string CodePrefix = $"{Prefix}Consent:";
        public const string Required = $"{CodePrefix}001";
        public const string OutdatedVersion = $"{CodePrefix}002";
    }

    public static class MyAccount
    {
        private const string CodePrefix = $"{Prefix}MyAccount:";
        public const string UserNotFound = $"{CodePrefix}001";
        public const string LastCompanyOwner = $"{CodePrefix}002";
    }

    public static class Account
    {
        private const string CodePrefix = $"{Prefix}Account:";
        public const string InvalidEmailConfirmationLink = $"{CodePrefix}001";
    }

    public static class JobMatch
    {
        private const string CodePrefix = $"{Prefix}JobMatch:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidState = $"{CodePrefix}002";
        public const string InvalidInput = $"{CodePrefix}003";
        public const string ResumeNotApproved = $"{CodePrefix}004";
        public const string JobHasNoRequirements = $"{CodePrefix}005";
    }

    public static class CareerNote
    {
        private const string CodePrefix = $"{Prefix}CareerNote:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidInput = $"{CodePrefix}002";
        public const string LimitReached = $"{CodePrefix}003";
    }

    public static class InterviewPractice
    {
        private const string CodePrefix = $"{Prefix}InterviewPractice:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidState = $"{CodePrefix}002";
        public const string InvalidInput = $"{CodePrefix}003";
        public const string QuestionNotFound = $"{CodePrefix}004";
        public const string TargetRoleRequired = $"{CodePrefix}005";
    }

    public static class Candidate
    {
        private const string CodePrefix = $"{Prefix}Candidate:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidInput = $"{CodePrefix}002";
        public const string Archived = $"{CodePrefix}003";
        public const string TenantRequired = $"{CodePrefix}004";
    }

    public static class CandidateResume
    {
        private const string CodePrefix = $"{Prefix}CandidateResume:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidState = $"{CodePrefix}002";
        public const string InvalidDraft = $"{CodePrefix}003";
    }

    public static class CandidateNote
    {
        private const string CodePrefix = $"{Prefix}CandidateNote:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidInput = $"{CodePrefix}002";
        public const string AuthorRequired = $"{CodePrefix}003";
    }

    public static class Pipeline
    {
        private const string CodePrefix = $"{Prefix}Pipeline:";
        public const string NotFound = $"{CodePrefix}001";
        public const string AlreadyExists = $"{CodePrefix}002";
        public const string InvalidStage = $"{CodePrefix}003";
        public const string InvalidInput = $"{CodePrefix}004";
    }

    public static class Evaluation
    {
        private const string CodePrefix = $"{Prefix}Evaluation:";
        public const string NotFound = $"{CodePrefix}001";
        public const string InvalidInput = $"{CodePrefix}002";
        public const string EvaluatorRequired = $"{CodePrefix}003";
    }

    public static class TalentSearch
    {
        private const string CodePrefix = $"{Prefix}TalentSearch:";
        public const string InvalidInput = $"{CodePrefix}001";
        public const string JobHasNoCriteria = $"{CodePrefix}002";
    }

    public static class Platform
    {
        private const string CodePrefix = $"{Prefix}Platform:";
        public const string HostRequired = $"{CodePrefix}001";
        public const string CompanyNotFound = $"{CodePrefix}002";
        public const string CompanyNameTaken = $"{CodePrefix}003";
        public const string UserNotFound = $"{CodePrefix}004";
        public const string OwnAccount = $"{CodePrefix}005";
        public const string InvalidInput = $"{CodePrefix}006";
    }

    public static class ProfilePhoto
    {
        private const string CodePrefix = $"{Prefix}ProfilePhoto:";
        public const string InvalidImage = $"{CodePrefix}001";
        public const string TooLarge = $"{CodePrefix}002";
    }

    public static class Notification
    {
        private const string CodePrefix = $"{Prefix}Notification:";
        public const string NotFound = $"{CodePrefix}001";
    }
}
