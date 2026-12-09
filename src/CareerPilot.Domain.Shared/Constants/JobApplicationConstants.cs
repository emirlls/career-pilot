namespace CareerPilot.Constants;

public static class JobApplicationConstants
{
    public const int PositionMaxLength = 200;
    public const int CompanyNameMaxLength = 200;
    public const int SourceMaxLength = 120;
    public const int JobUrlMaxLength = 2048;
    public const int NotesMaxLength = 5_000;
    public const int StageMaxLength = 20;

    /// <summary>The source of an application made to a posting published on CareerPilot.</summary>
    public const string CareerPilotSource = "CareerPilot";

    /// <summary>How far in the future an application date may be recorded.</summary>
    public const int MaxAppliedAtFutureDays = 1;

    /// <summary>How far in the past a follow-up date may be recorded.</summary>
    public const int MaxFollowUpPastYears = 10;
}
