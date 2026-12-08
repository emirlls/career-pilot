using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Enums;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.MyAccount;

public interface IMyAccountAppService : IApplicationService
{
    Task<OnboardingDto> GetOnboardingAsync(CancellationToken cancellationToken = default);

    /// <summary>Every consent type with the current text version and the user's decision.</summary>
    Task<List<ConsentDto>> GetConsentsAsync(CancellationToken cancellationToken = default);

    Task<ConsentDto> AcceptConsentAsync(ConsentAcceptDto input, CancellationToken cancellationToken = default);

    /// <summary>Features that need the consent stop working until it is given again; data already stored stays.</summary>
    Task<ConsentDto> WithdrawConsentAsync(ConsentType type, CancellationToken cancellationToken = default);

    /// <summary>Leaves every company and blocks sign-in; the data stays and an administrator can reactivate the account.</summary>
    Task DeactivateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Irreversibly removes the user's personal data (resumes and files, parses, profile, personal jobs, applications,
    /// AI tasks, consents), leaves every company and deactivates the account.
    /// </summary>
    Task<PersonalDataDeletionDto> DeletePersonalDataAsync(PersonalDataDeletionRequestDto input, CancellationToken cancellationToken = default);
}
