using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.Platform;

public class PlatformUserListInput : PagedListInput
{
    /// <summary>Text searched in the user name, e-mail, name and surname.</summary>
    public string? Filter { get; set; }
}
