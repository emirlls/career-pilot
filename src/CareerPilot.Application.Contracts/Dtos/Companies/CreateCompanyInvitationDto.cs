using System.ComponentModel.DataAnnotations;
using CareerPilot.Enums.Companies;

namespace CareerPilot.Dtos.Companies;

public sealed class CreateCompanyInvitationDto
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [EnumDataType(typeof(CompanyRole))]
    public CompanyRole Role { get; set; }

    [Range(1, 168)]
    public int ValidityHours { get; set; } = 72;
}
