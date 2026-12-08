namespace CareerPilot.Constants;

public static class LocalAiServiceConstants
{
    public const string ConfigurationSection = "Ai";
    public const string DefaultBaseUrl = "http://127.0.0.1:8000";

    public const string ChatPath = "v1/chat";
    public const string ResumeParsePath = "v1/resumes/parse";
    public const string JobRequirementsPath = "v1/jobs/requirements";
    public const string ReadinessPath = "health/ready";
    public const string MultipartFileField = "file";

    /// <summary>
    /// CPU-only inference of a small quantized model on the VDS can take minutes for a long resume, so the
    /// timeouts are generous; the AI service enforces its own (shorter) runtime timeout first.
    /// </summary>
    public const int DefaultChatTimeoutSeconds = 900;
    public const int DefaultResumeParseTimeoutSeconds = 960;
    public const int ReadinessTimeoutSeconds = 5;
    public const int MinTimeoutSeconds = 10;
    public const int MaxTimeoutSeconds = 3_600;

    public const string HealthCheckName = "local-ai";
    public const string ReadinessTag = "ready";

    /// <summary>Upper bound of a chat answer accepted from the AI service.</summary>
    public const int MaxChatContentLength = AiTaskConstants.ResultMaxLength;
}
