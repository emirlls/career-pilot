namespace CareerPilot.Constants;

public static class CareerNoteConstants
{
    public const int TitleMaxLength = 200;
    public const int ContentMaxLength = 8_000;

    /// <summary>Keeps the assistant's search space (and embedding work) bounded per user.</summary>
    public const int MaxNotesPerUser = 500;
}
