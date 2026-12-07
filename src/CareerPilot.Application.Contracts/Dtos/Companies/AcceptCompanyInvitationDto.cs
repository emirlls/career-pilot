using System.ComponentModel.DataAnnotations;

namespace CareerPilot.Dtos.Companies;

public sealed class AcceptCompanyInvitationDto
{
    [Required, StringLength(128, MinimumLength = 32)]
    public string Token { get; set; } = string.Empty;
}
