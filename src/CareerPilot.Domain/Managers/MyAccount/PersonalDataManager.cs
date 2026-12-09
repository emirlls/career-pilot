using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Managers.Documents;
using CareerPilot.Managers.Matching;
using CareerPilot.Managers.ProfilePhotos;
using CareerPilot.Models.MyAccount;
using CareerPilot.Repositories.AiTasks;
using CareerPilot.Repositories.CareerNotes;
using CareerPilot.Repositories.Companies;
using CareerPilot.Repositories.Consents;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.IndividualProfiles;
using CareerPilot.Repositories.Interviews;
using CareerPilot.Repositories.JobApplications;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Notifications;
using CareerPilot.Repositories.Talent;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Managers.MyAccount;

/// <summary>
/// Ends a user's participation: leaving the companies and removing every personal record the platform keeps about
/// the user (resumes and their files, parses, matches and embeddings, profile and its photo, personal jobs,
/// applications, AI tasks, consents). Records
/// are removed physically, including the ones that were soft deleted before, in every tenant.
/// Company data the user created for a company (company jobs, invitations) stays with the company, and so do the
/// resume copies the user shared by applying to a posting: only their link to the account is removed.
/// </summary>
public class PersonalDataManager : DomainService
{
    private readonly ICompanyMembershipRepository _companyMembershipRepository;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IIndividualProfileRepository _individualProfileRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly ICareerNoteRepository _careerNoteRepository;
    private readonly IInterviewPracticeRepository _interviewPracticeRepository;
    private readonly IAiTaskRepository _aiTaskRepository;
    private readonly IUserConsentRepository _userConsentRepository;
    private readonly IDataFilter _dataFilter;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly JobMatchManager _jobMatchManager;
    private readonly ProfilePhotoManager _profilePhotoManager;
    private readonly INotificationRepository _notificationRepository;
    private readonly ICandidateRepository _candidateRepository;

    public PersonalDataManager(
        ICompanyMembershipRepository companyMembershipRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IIndividualProfileRepository individualProfileRepository,
        IJobRepository jobRepository,
        IJobApplicationRepository jobApplicationRepository,
        ICareerNoteRepository careerNoteRepository,
        IInterviewPracticeRepository interviewPracticeRepository,
        IAiTaskRepository aiTaskRepository,
        IUserConsentRepository userConsentRepository,
        IDataFilter dataFilter,
        ResumeDocumentManager resumeDocumentManager,
        JobMatchManager jobMatchManager,
        ProfilePhotoManager profilePhotoManager,
        INotificationRepository notificationRepository,
        ICandidateRepository candidateRepository
    )
    {
        _companyMembershipRepository = companyMembershipRepository;
        _resumeDocumentRepository = resumeDocumentRepository;
        _individualProfileRepository = individualProfileRepository;
        _jobRepository = jobRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _careerNoteRepository = careerNoteRepository;
        _interviewPracticeRepository = interviewPracticeRepository;
        _aiTaskRepository = aiTaskRepository;
        _userConsentRepository = userConsentRepository;
        _dataFilter = dataFilter;
        _resumeDocumentManager = resumeDocumentManager;
        _jobMatchManager = jobMatchManager;
        _profilePhotoManager = profilePhotoManager;
        _notificationRepository = notificationRepository;
        _candidateRepository = candidateRepository;
    }

    /// <summary>
    /// Deactivates the user's memberships in every company. A company must keep an owner, so the last active owner
    /// of a company has to hand ownership over first.
    /// </summary>
    public async Task LeaveCompaniesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var memberships = await _companyMembershipRepository.GetActiveListByUserIdAcrossTenantsAsync(userId, cancellationToken);
        foreach (var membership in memberships.Where(m => m.Role == CompanyRole.Owner))
        {
            if (await _companyMembershipRepository.GetActiveOwnerCountAsync(membership.TenantId!.Value, cancellationToken) <= 1)
            {
                throw new BusinessException(ExceptionCodes.MyAccount.LastCompanyOwner);
            }
        }

        using (_dataFilter.Disable<IMultiTenant>())
        {
            foreach (var membership in memberships)
            {
                membership.Deactivate();
            }

            await _companyMembershipRepository.UpdateManyAsync(memberships, autoSave: true, cancellationToken);
        }
    }

    public async Task<PersonalDataDeletionSummary> DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        using (_dataFilter.Disable<IMultiTenant>())
        using (_dataFilter.Disable<ISoftDelete>())
        {
            var jobMatches = await _jobMatchManager.DeleteForUserAsync(userId, cancellationToken);

            var documents = await _resumeDocumentRepository.GetAllOwnedAsync(userId, cancellationToken);
            foreach (var document in documents)
            {
                await _resumeDocumentManager.DeleteAsync(document, cancellationToken);
            }

            var applications = await _jobApplicationRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _jobApplicationRepository.HardDeleteAsync(applications, autoSave: true, cancellationToken);

            var notes = await _careerNoteRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _careerNoteRepository.HardDeleteAsync(notes, autoSave: true, cancellationToken);

            var practices = await _interviewPracticeRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _interviewPracticeRepository.HardDeleteAsync(practices, autoSave: true, cancellationToken);

            var jobs = await _jobRepository.GetAllPersonalAsync(userId, cancellationToken);
            await _jobRepository.HardDeleteAsync(jobs, autoSave: true, cancellationToken);

            var profile = await _individualProfileRepository.FindByUserIdAsync(userId, includeDetails: true, cancellationToken);
            if (profile is not null)
            {
                await _individualProfileRepository.HardDeleteAsync(profile, autoSave: true, cancellationToken);
            }

            var aiTasks = await _aiTaskRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _aiTaskRepository.DeleteManyAsync(aiTasks, autoSave: true, cancellationToken);

            var consents = await _userConsentRepository.GetListByUserAsync(userId, cancellationToken);
            await _userConsentRepository.DeleteManyAsync(consents, autoSave: true, cancellationToken);

            var applicants = await _candidateRepository.GetListByApplicantAsync(userId, cancellationToken);
            foreach (var applicant in applicants)
            {
                applicant.UnlinkApplicant();
            }

            await _candidateRepository.UpdateManyAsync(applicants, autoSave: true, cancellationToken);

            var photo = await _profilePhotoManager.DeleteUserAsync(userId, cancellationToken);
            var notifications = await _notificationRepository.DeleteOwnedAsync(userId, cancellationToken);

            return new PersonalDataDeletionSummary(
                documents.Count,
                jobMatches,
                profile is not null,
                jobs.Count,
                applications.Count,
                notes.Count,
                practices.Count,
                aiTasks.Count,
                consents.Count,
                photo,
                notifications
            );
        }
    }
}
