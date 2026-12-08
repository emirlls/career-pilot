using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Managers.Documents;
using CareerPilot.Managers.Matching;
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
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Managers.MyAccount;

/// <summary>
/// Ends a user's participation: leaving the companies and removing every personal record the platform keeps about
/// the user (resumes and their files, parses, matches and embeddings, profile, personal jobs, applications, AI tasks,
/// consents). Records
/// are removed physically, including the ones that were soft deleted before, in every tenant.
/// Company data the user created for a company (company jobs, invitations) stays with the company.
/// </summary>
public class PersonalDataManager : DomainService
{
    private readonly ICompanyMembershipRepository _iCompanyMembershipRepository;
    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly IIndividualProfileRepository _iIndividualProfileRepository;
    private readonly IJobRepository _iJobRepository;
    private readonly IJobApplicationRepository _iJobApplicationRepository;
    private readonly ICareerNoteRepository _iCareerNoteRepository;
    private readonly IInterviewPracticeRepository _iInterviewPracticeRepository;
    private readonly IAiTaskRepository _iAiTaskRepository;
    private readonly IUserConsentRepository _iUserConsentRepository;
    private readonly IDataFilter _iDataFilter;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly JobMatchManager _jobMatchManager;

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
        JobMatchManager jobMatchManager
    )
    {
        _iCompanyMembershipRepository = companyMembershipRepository;
        _iResumeDocumentRepository = resumeDocumentRepository;
        _iIndividualProfileRepository = individualProfileRepository;
        _iJobRepository = jobRepository;
        _iJobApplicationRepository = jobApplicationRepository;
        _iCareerNoteRepository = careerNoteRepository;
        _iInterviewPracticeRepository = interviewPracticeRepository;
        _iAiTaskRepository = aiTaskRepository;
        _iUserConsentRepository = userConsentRepository;
        _iDataFilter = dataFilter;
        _resumeDocumentManager = resumeDocumentManager;
        _jobMatchManager = jobMatchManager;
    }

    /// <summary>
    /// Deactivates the user's memberships in every company. A company must keep an owner, so the last active owner
    /// of a company has to hand ownership over first.
    /// </summary>
    public async Task LeaveCompaniesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var memberships = await _iCompanyMembershipRepository.GetActiveListByUserIdAcrossTenantsAsync(userId, cancellationToken);
        foreach (var membership in memberships.Where(m => m.Role == CompanyRole.Owner))
        {
            if (await _iCompanyMembershipRepository.GetActiveOwnerCountAsync(membership.TenantId!.Value, cancellationToken) <= 1)
            {
                throw new BusinessException(ExceptionCodes.MyAccount.LastCompanyOwner);
            }
        }

        using (_iDataFilter.Disable<IMultiTenant>())
        {
            foreach (var membership in memberships)
            {
                membership.Deactivate();
            }

            await _iCompanyMembershipRepository.UpdateManyAsync(memberships, autoSave: true, cancellationToken);
        }
    }

    public async Task<PersonalDataDeletionSummary> DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        using (_iDataFilter.Disable<IMultiTenant>())
        using (_iDataFilter.Disable<ISoftDelete>())
        {
            var jobMatches = await _jobMatchManager.DeleteForUserAsync(userId, cancellationToken);

            var documents = await _iResumeDocumentRepository.GetAllOwnedAsync(userId, cancellationToken);
            foreach (var document in documents)
            {
                await _resumeDocumentManager.DeleteAsync(document, cancellationToken);
            }

            var applications = await _iJobApplicationRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _iJobApplicationRepository.HardDeleteAsync(applications, autoSave: true, cancellationToken);

            var notes = await _iCareerNoteRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _iCareerNoteRepository.HardDeleteAsync(notes, autoSave: true, cancellationToken);

            var practices = await _iInterviewPracticeRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _iInterviewPracticeRepository.HardDeleteAsync(practices, autoSave: true, cancellationToken);

            var jobs = await _iJobRepository.GetAllPersonalAsync(userId, cancellationToken);
            await _iJobRepository.HardDeleteAsync(jobs, autoSave: true, cancellationToken);

            var profile = await _iIndividualProfileRepository.FindByUserIdAsync(userId, includeDetails: true, cancellationToken);
            if (profile is not null)
            {
                await _iIndividualProfileRepository.HardDeleteAsync(profile, autoSave: true, cancellationToken);
            }

            var aiTasks = await _iAiTaskRepository.GetAllOwnedAsync(userId, cancellationToken);
            await _iAiTaskRepository.DeleteManyAsync(aiTasks, autoSave: true, cancellationToken);

            var consents = await _iUserConsentRepository.GetListByUserAsync(userId, cancellationToken);
            await _iUserConsentRepository.DeleteManyAsync(consents, autoSave: true, cancellationToken);

            return new PersonalDataDeletionSummary(
                documents.Count,
                jobMatches,
                profile is not null,
                jobs.Count,
                applications.Count,
                notes.Count,
                practices.Count,
                aiTasks.Count,
                consents.Count
            );
        }
    }
}
