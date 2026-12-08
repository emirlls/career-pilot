using System;
using CareerPilot.Dtos.Common;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Platform;

public class PlatformJobListInput : PagedListInput
{
    /// <summary>Text searched in the title and the company name.</summary>
    public string? Filter { get; set; }

    public JobStatus? Status { get; set; }

    /// <summary><c>true</c> for jobs individuals saved, <c>false</c> for company jobs, <c>null</c> for both.</summary>
    public bool? IsPersonal { get; set; }

    /// <summary>Only the jobs of this company.</summary>
    public Guid? TenantId { get; set; }
}
