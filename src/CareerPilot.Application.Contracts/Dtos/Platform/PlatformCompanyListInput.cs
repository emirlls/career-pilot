using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.Platform;

public class PlatformCompanyListInput : PagedListInput
{
    /// <summary>Text searched in the company name.</summary>
    public string? Filter { get; set; }
}
