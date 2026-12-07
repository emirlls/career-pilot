using System.ComponentModel.DataAnnotations;

namespace CareerPilot.Dtos.Companies;

public sealed class CreateInitialOwnerInvitationDto
{
    [Required]
    public Guid TenantId { get; set; }

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Range(1, 168)]
    public int ValidityHours { get; set; } = 72;
}
