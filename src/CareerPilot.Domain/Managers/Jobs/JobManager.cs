using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Jobs;
using CareerPilot.Enums;
using CareerPilot.Managers.Matching;
using CareerPilot.Repositories.CareerNotes;
using CareerPilot.Repositories.Interviews;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Talent;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Jobs;

/// <summary>Removes a job together with what only makes sense with it; call it inside the job's tenant.</summary>
public class JobManager : DomainService
{
    private readonly IJobRepository _jobRepository;
    private readonly JobMatchManager _jobMatchManager;
    private readonly ICareerNoteRepository _careerNoteRepository;
    private readonly IInterviewPracticeRepository _interviewPracticeRepository;
    private readonly IPipelineEntryRepository _pipelineEntryRepository;

    public JobManager(
        IJobRepository jobRepository,
        JobMatchManager jobMatchManager,
        ICareerNoteRepository careerNoteRepository,
        IInterviewPracticeRepository interviewPracticeRepository,
        IPipelineEntryRepository pipelineEntryRepository
    )
    {
        _jobRepository = jobRepository;
        _jobMatchManager = jobMatchManager;
        _careerNoteRepository = careerNoteRepository;
        _interviewPracticeRepository = interviewPracticeRepository;
        _pipelineEntryRepository = pipelineEntryRepository;
    }

    /// <summary>Closes the published jobs of the current company, so they leave the public list (company deletion).</summary>
    public async Task CloseCompanyJobsAsync(CancellationToken cancellationToken = default)
    {
        var jobs = await _jobRepository.GetListAsync(
            j => j.TenantId != null && j.Status == JobStatus.Published, cancellationToken: cancellationToken);
        foreach (var job in jobs)
        {
            job.Close();
        }

        await _jobRepository.UpdateManyAsync(jobs, autoSave: true, cancellationToken);
    }

    public async Task DeleteAsync(Job job, CancellationToken cancellationToken = default)
    {
        // The job is soft deleted, but its matches quote resumes and go for good, with its vectors.
        await _jobMatchManager.DeleteForJobAsync(job.Id, cancellationToken);

        // Notes and interview practices are the users' own work: they stay, without the link to the job.
        await _careerNoteRepository.DetachJobAsync(job.Id, cancellationToken);
        await _interviewPracticeRepository.DetachJobAsync(job.Id, cancellationToken);

        if (!job.IsPersonal)
        {
            var entries = await _pipelineEntryRepository.GetListByJobAsync(job.Id, stage: null, cancellationToken);
            await _pipelineEntryRepository.DeleteManyAsync(entries, autoSave: true, cancellationToken);
        }

        await _jobRepository.DeleteAsync(job, autoSave: true, cancellationToken);
    }
}
