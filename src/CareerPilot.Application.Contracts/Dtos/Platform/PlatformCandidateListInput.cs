using System;
using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.Platform;

public class PlatformCandidateListInput : PagedListInput
{
    /// <summary>Text searched in the name, e-mail, headline and location.</summary>
    public string? Filter { get; set; }

    /// <summary>Only the candidates of this company.</summary>
    public Guid? TenantId { get; set; }
}
