using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Entities.Consents;
using CareerPilot.Enums;
using CareerPilot.Repositories.Consents;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Consents;

public class ConsentManager : DomainService
{
    private readonly IUserConsentRepository _iUserConsentRepository;

    public ConsentManager(IUserConsentRepository userConsentRepository)
    {
        _iUserConsentRepository = userConsentRepository;
    }

    public static string GetCurrentVersion(ConsentType type)
    {
        return ConsentConstants.CurrentVersions.TryGetValue(type, out var version)
            ? version
            : throw new BusinessException(ExceptionCodes.Consent.Required);
    }

    public async Task<bool> IsGrantedAsync(Guid userId, ConsentType type, CancellationToken cancellationToken = default)
    {
        var consent = await _iUserConsentRepository.FindByUserAsync(userId, type, cancellationToken);
        return consent is not null && consent.IsGranted(GetCurrentVersion(type));
    }

    /// <summary>Stops a feature that processes personal data until the user accepted the current text.</summary>
    public async Task EnsureGrantedAsync(Guid userId, ConsentType type, CancellationToken cancellationToken = default)
    {
        if (!await IsGrantedAsync(userId, type, cancellationToken))
        {
            throw new BusinessException(ExceptionCodes.Consent.Required).WithData(ExceptionDataKeys.ConsentType, type.ToString());
        }
    }

    /// <param name="version">The version the user was shown; accepting an outdated text is refused.</param>
    public async Task<UserConsent> AcceptAsync(Guid userId, ConsentType type, string version, CancellationToken cancellationToken = default)
    {
        if (version != GetCurrentVersion(type))
        {
            throw new BusinessException(ExceptionCodes.Consent.OutdatedVersion);
        }

        var consent = await _iUserConsentRepository.FindByUserAsync(userId, type, cancellationToken);
        if (consent is null)
        {
            consent = new UserConsent(GuidGenerator.Create(), userId, type, version, Clock.Now);
            return await _iUserConsentRepository.InsertAsync(consent, autoSave: true, cancellationToken);
        }

        consent.Accept(version, Clock.Now);
        return await _iUserConsentRepository.UpdateAsync(consent, autoSave: true, cancellationToken);
    }

    public async Task WithdrawAsync(Guid userId, ConsentType type, CancellationToken cancellationToken = default)
    {
        var consent = await _iUserConsentRepository.FindByUserAsync(userId, type, cancellationToken);
        if (consent is null)
        {
            return;
        }

        consent.Withdraw(Clock.Now);
        await _iUserConsentRepository.UpdateAsync(consent, autoSave: true, cancellationToken);
    }
}
