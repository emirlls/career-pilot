using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.MyAccount;

/// <param name="CurrentVersion">The version of the text the client must show and send back on acceptance.</param>
/// <param name="AcceptedVersion">The version the user last accepted, null if never.</param>
public record ConsentDto(
    ConsentType Type,
    string CurrentVersion,
    string? AcceptedVersion,
    DateTime? AcceptedAt,
    DateTime? WithdrawnAt,
    bool IsGranted
);
