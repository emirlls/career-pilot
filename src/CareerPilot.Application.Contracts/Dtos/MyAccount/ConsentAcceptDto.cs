using CareerPilot.Enums;

namespace CareerPilot.Dtos.MyAccount;

/// <param name="Version">The version of the text the user was shown.</param>
public record ConsentAcceptDto(ConsentType Type, string Version);
