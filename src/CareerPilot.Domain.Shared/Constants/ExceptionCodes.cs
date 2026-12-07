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
}

public static class ExceptionDataKeys
{
    public const string Parameter = "Parameter";
}
