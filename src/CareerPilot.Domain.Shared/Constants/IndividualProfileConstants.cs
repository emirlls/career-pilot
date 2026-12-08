namespace CareerPilot.Constants;

public static class IndividualProfileConstants
{
    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;
    public const int HeadlineMaxLength = 300;
    public const int LocationMaxLength = 120;
    public const int SummaryMaxLength = 2000;
    public const int CareerGoalMaxLength = 500;

    /// <summary>Profile dates are <c>YYYY</c> or <c>YYYY-MM</c>, like resume dates.</summary>
    public const int DateMaxLength = 7;
    public const int CompanyMaxLength = 200;
    public const int TitleMaxLength = 200;
    public const int ExperienceDescriptionMaxLength = 4_000;
    public const int InstitutionMaxLength = 200;
    public const int DegreeMaxLength = 200;
    public const int FieldMaxLength = 200;
    public const int SkillNameMaxLength = 100;
    public const int LanguageNameMaxLength = 100;
    public const int LanguageLevelMaxLength = 100;
    public const int CertificationNameMaxLength = 500;
    public const int CertificationIssuerMaxLength = 200;
    public const int TargetPositionMaxLength = 200;
    public const int PreferredLocationMaxLength = 120;
    public const int PreferencesJsonMaxLength = 8_000;
    public const string EmptyJsonArray = "[]";

    public const int MaxExperienceCount = 50;
    public const int MaxEducationCount = 20;
    public const int MaxSkillCount = 100;
    public const int MaxLanguageCount = 20;
    public const int MaxCertificationCount = 50;
    public const int MaxTargetPositionCount = 10;
    public const int MaxPreferredLocationCount = 10;
    public const int MaxWorkModeCount = 3;
    public const int MaxEmploymentTypeCount = 5;

    /// <summary>Names of what an approved resume parse filled in, reported back to the client.</summary>
    public static class AppliedFields
    {
        public const string FirstName = "firstName";
        public const string LastName = "lastName";
        public const string Headline = "headline";
        public const string Location = "location";
        public const string Summary = "summary";
        public const string Experiences = "experiences";
        public const string Education = "education";
        public const string Skills = "skills";
        public const string Languages = "languages";
        public const string Certifications = "certifications";
    }
}
