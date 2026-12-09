using System;
using CareerPilot.Enums;

namespace CareerPilot.Companies;

/// <param name="CompanyName">The company's name; <c>null</c> when it is not known, and the mail then leaves it out.</param>
/// <param name="Token">The secret of the invitation link.</param>
public record CompanyInvitationMail(string Email, string? CompanyName, CompanyRole Role, string Token, DateTime ExpiresAt);
