namespace CareerPilot.Constants;

public static class AiTaskConstants
{
    public const int InputJsonMaxLength = 32_768;
    public const int ResultMaxLength = 32_000;
    public const int ModelNameMaxLength = 128;
    public const int FailureCodeMaxLength = 128;
    public const int StatusMaxLength = 24;
    public const int KindMaxLength = 32;

    public const int MinMessageCount = 1;
    public const int MaxMessageCount = 32;
    public const int MessageContentMaxLength = 12_000;
    public const int TotalContentMaxLength = 24_000;
    public const double MinTemperature = 0;
    public const double MaxTemperature = 1;
    public const double DefaultTemperature = 0.2;

    /// <summary>Attempts before a task is marked failed; transient errors (runtime busy/unavailable) are retried.</summary>
    public const int MaxAttemptCount = 3;

    /// <summary>A task left in processing longer than this (e.g. the API restarted mid-inference) is picked up again.</summary>
    public const int StaleProcessingMinutes = 30;

    public const int WorkerPeriodMilliseconds = 5_000;
    public const int WorkerBatchSize = 5;
    public const string WorkerLockName = "CareerPilot:AiTaskProcessingWorker";
}
