using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Enums;
using CareerPilot.Repositories.Matching;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Matching;

/// <summary>
/// Keeps matches and stored vectors in step with their sources: when a resume or a job goes, its matches (which
/// quote resume passages) and its embeddings go with it.
/// </summary>
public class JobMatchManager : DomainService
{
    private readonly IJobMatchRepository _jobMatchRepository;
    private readonly ITextEmbeddingRepository _textEmbeddingRepository;

    public JobMatchManager(IJobMatchRepository jobMatchRepository, ITextEmbeddingRepository textEmbeddingRepository)
    {
        _jobMatchRepository = jobMatchRepository;
        _textEmbeddingRepository = textEmbeddingRepository;
    }

    public async Task DeleteForResumeDocumentAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
    {
        await _jobMatchRepository.DeleteByResumeDocumentAsync(resumeDocumentId, cancellationToken);
        await _textEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.Resume, resumeDocumentId, cancellationToken);
    }

    public async Task DeleteForJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        await _jobMatchRepository.DeleteByJobAsync(jobId, cancellationToken);
        await _textEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.Job, jobId, cancellationToken);
        await _textEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.JobPosting, jobId, cancellationToken);
    }

    /// <returns>The number of matches removed.</returns>
    public async Task<int> DeleteForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var matchCount = await _jobMatchRepository.DeleteAllOwnedAsync(userId, cancellationToken);
        await _textEmbeddingRepository.DeleteAllOwnedAsync(userId, cancellationToken);
        return matchCount;
    }
}
