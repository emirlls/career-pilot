using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Enums;
using CareerPilot.Identity;
using CareerPilot.Managers.Consents;
using CareerPilot.Managers.MyAccount;
using CareerPilot.Permissions.MyAccount;
using CareerPilot.Profiles.MyAccount;
using CareerPilot.Repositories.Consents;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.IndividualProfiles;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Users;

namespace CareerPilot.Services.MyAccount;

[Authorize]
public class MyAccountAppService : CareerPilotAppService, IMyAccountAppService
{
    private readonly IUserConsentRepository _userConsentRepository;
    private readonly IIndividualProfileRepository _individualProfileRepository;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IUserAccountService _userAccountService;
    private readonly ConsentManager _consentManager;
    private readonly PersonalDataManager _personalDataManager;
    private readonly ConsentMapper _consentMapper;

    public MyAccountAppService(
        IUserConsentRepository userConsentRepository,
        IIndividualProfileRepository individualProfileRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IUserAccountService userAccountService,
        ConsentManager consentManager,
        PersonalDataManager personalDataManager,
        ConsentMapper consentMapper
    )
    {
        _userConsentRepository = userConsentRepository;
        _individualProfileRepository = individualProfileRepository;
        _resumeDocumentRepository = resumeDocumentRepository;
        _userAccountService = userAccountService;
        _consentManager = consentManager;
        _personalDataManager = personalDataManager;
        _consentMapper = consentMapper;
    }

    [Authorize(MyAccountPermissions.Default)]
    public async Task<OnboardingDto> GetOnboardingAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var consents = await GetConsentsAsync(cancellationToken);
        var privacyNoticeAccepted = consents.Any(c => c.Type == ConsentType.PrivacyNotice && c.IsGranted);
        var aiProcessingAccepted = consents.Any(c => c.Type == ConsentType.AiProcessing && c.IsGranted);
        var hasProfile = await _individualProfileRepository.FindByUserIdAsync(userId, cancellationToken: cancellationToken) is not null;

        var resumeCount = await _resumeDocumentRepository.GetOwnedCountAsync(userId, cancellationToken);

        var pendingSteps = new List<string>();
        if (!privacyNoticeAccepted)
        {
            pendingSteps.Add(OnboardingConstants.Steps.PrivacyNotice);
        }

        if (!hasProfile)
        {
            pendingSteps.Add(OnboardingConstants.Steps.Profile);
        }

        if (resumeCount == 0)
        {
            pendingSteps.Add(OnboardingConstants.Steps.Resume);
        }

        return new OnboardingDto(
            privacyNoticeAccepted,
            aiProcessingAccepted,
            hasProfile,
            resumeCount,
            pendingSteps,
            pendingSteps.Count == 0
        );
    }

    [Authorize(MyAccountPermissions.Default)]
    public async Task<List<ConsentDto>> GetConsentsAsync(CancellationToken cancellationToken = default)
    {
        var consents = await _userConsentRepository.GetListByUserAsync(CurrentUser.GetId(), cancellationToken);

        return ConsentConstants.CurrentVersions
            .OrderBy(pair => pair.Key)
            .Select(pair => _consentMapper.ToDto(pair.Key, pair.Value, consents.FirstOrDefault(c => c.Type == pair.Key)))
            .ToList();
    }

    [Authorize(MyAccountPermissions.Manage)]
    public async Task<ConsentDto> AcceptConsentAsync(ConsentAcceptDto input, CancellationToken cancellationToken = default)
    {
        var consent = await _consentManager.AcceptAsync(CurrentUser.GetId(), input.Type, input.Version, cancellationToken);
        return _consentMapper.ToDto(input.Type, ConsentManager.GetCurrentVersion(input.Type), consent);
    }

    [Authorize(MyAccountPermissions.Manage)]
    public async Task<ConsentDto> WithdrawConsentAsync(ConsentType type, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.WithdrawAsync(userId, type, cancellationToken);

        var consent = await _userConsentRepository.FindByUserAsync(userId, type, cancellationToken);
        return _consentMapper.ToDto(type, ConsentManager.GetCurrentVersion(type), consent);
    }

    [Authorize(MyAccountPermissions.Manage)]
    public async Task DeactivateAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _personalDataManager.LeaveCompaniesAsync(userId, cancellationToken);
        await _userAccountService.DeactivateAsync(userId, removePersonalDetails: false, cancellationToken);
    }

    [Authorize(MyAccountPermissions.Manage)]
    public async Task<PersonalDataDeletionDto> DeletePersonalDataAsync(
        PersonalDataDeletionRequestDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();

        // Leaving the companies first: if the user is a company's last owner nothing is deleted.
        await _personalDataManager.LeaveCompaniesAsync(userId, cancellationToken);
        var summary = await _personalDataManager.DeleteAsync(userId, cancellationToken);
        await _userAccountService.DeactivateAsync(userId, removePersonalDetails: true, cancellationToken);

        return new PersonalDataDeletionDto(
            summary.ResumeDocuments,
            summary.JobMatches,
            summary.Profile,
            summary.PersonalJobs,
            summary.JobApplications,
            summary.CareerNotes,
            summary.InterviewPractices,
            summary.AiTasks,
            summary.Consents,
            summary.ProfilePhoto,
            summary.Notifications
        );
    }
}
