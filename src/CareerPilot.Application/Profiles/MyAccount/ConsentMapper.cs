using CareerPilot.Dtos.MyAccount;
using CareerPilot.Entities.Consents;
using CareerPilot.Enums;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.MyAccount;

public class ConsentMapper : ITransientDependency
{
    /// <param name="consent">The user's record, null if the user never decided on this type.</param>
    public ConsentDto ToDto(ConsentType type, string currentVersion, UserConsent? consent)
    {
        return new ConsentDto(
            type,
            currentVersion,
            consent?.Version,
            consent?.AcceptedAt,
            consent?.WithdrawnAt,
            consent?.IsGranted(currentVersion) ?? false
        );
    }
}
