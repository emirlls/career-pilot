using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Constants;

public static class ConsentConstants
{
    /// <summary>
    /// The version of each text the user agrees to. Changing a text means a new version here: earlier acceptances
    /// then no longer count and the client asks again.
    /// </summary>
    public const string PrivacyNoticeVersion = "2026-12-08";
    public const string AiProcessingVersion = "2026-12-08";

    public const int VersionMaxLength = 32;
    public const int TypeMaxLength = 32;

    public static IReadOnlyDictionary<ConsentType, string> CurrentVersions { get; } = new Dictionary<ConsentType, string>
    {
        [ConsentType.PrivacyNotice] = PrivacyNoticeVersion,
        [ConsentType.AiProcessing] = AiProcessingVersion
    };
}
