namespace CareerPilot.Dtos.MyAccount;

/// <param name="Confirmation">Must be the confirmation text the client shows, so the deletion is never accidental.</param>
public record PersonalDataDeletionRequestDto(string Confirmation);
