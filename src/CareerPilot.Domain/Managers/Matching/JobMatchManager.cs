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
    private readonly IJobMatchRepository _iJobMatchRepository;
    private readonly ITextEmbeddingRepository _iTextEmbeddingRepository;

    public JobMatchManager(IJobMatchRepository jobMatchRepository, ITextEmbeddingRepository textEmbeddingRepository)
    {
        _iJobMatchRepository = jobMatchRepository;
        _iTextEmbeddingRepository = textEmbeddingRepository;
    }

    public async Task DeleteForResumeDocumentAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
    {
        await _iJobMatchRepository.DeleteByResumeDocumentAsync(resumeDocumentId, cancellationToken);
        await _iTextEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.Resume, resumeDocumentId, cancellationToken);
    }

    public async Task DeleteForJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        await _iJobMatchRepository.DeleteByJobAsync(jobId, cancellationToken);
        await _iTextEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.Job, jobId, cancellationToken);
        await _iTextEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.JobPosting, jobId, cancellationToken);
    }

    /// <returns>The number of matches removed.</returns>
    public async Task<int> DeleteForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var matchCount = await _iJobMatchRepository.DeleteAllOwnedAsync(userId, cancellationToken);
        await _iTextEmbeddingRepository.DeleteAllOwnedAsync(userId, cancellationToken);
        return matchCount;
    }
}
