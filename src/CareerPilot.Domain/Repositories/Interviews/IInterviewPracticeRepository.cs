using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Interviews;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Interviews;

public interface IInterviewPracticeRepository : IRepository<InterviewPractice, Guid>
{
    Task<InterviewPractice?> FindOwnedAsync(Guid id, Guid userId, bool includeDetails = true, CancellationToken cancellationToken = default);

    Task<List<InterviewPractice>> GetOwnedListAsync(
        Guid userId,
        Guid? jobId,
        int skipCount,
        int maxResultCount,
        bool includeDetails = true,
        CancellationToken cancellationToken = default);

    Task<long> GetOwnedCountAsync(Guid userId, Guid? jobId = null, CancellationToken cancellationToken = default);

    /// <summary>The practice whose questions the AI task generates.</summary>
    Task<InterviewPractice?> FindByQuestionsTaskAsync(Guid aiTaskId, CancellationToken cancellationToken = default);

    /// <summary>The practice with a question whose current feedback the AI task writes.</summary>
    Task<InterviewPractice?> FindByFeedbackTaskAsync(Guid aiTaskId, CancellationToken cancellationToken = default);

    /// <summary>Every practice of the user with its questions; the caller decides which data filters apply.</summary>
    Task<List<InterviewPractice>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Unlinks the practices from a deleted job; their role and questions stay.</summary>
    Task DetachJobAsync(Guid jobId, CancellationToken cancellationToken = default);
}
