using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.InterviewPractices;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.InterviewPractices;

public interface IInterviewPracticeAppService : IApplicationService
{
    /// <summary>Starts a practice; questions are generated in the background (status <c>Preparing</c> → <c>Ready</c>).</summary>
    Task<InterviewPracticeDto> CreateAsync(InterviewPracticeCreateDto input, CancellationToken cancellationToken = default);

    Task<InterviewPracticeDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<InterviewPracticeDto>> GetListAsync(InterviewPracticeListInput input, CancellationToken cancellationToken = default);

    /// <summary>Saves the answer and queues feedback on it; answering again replaces the earlier answer and feedback.</summary>
    Task<InterviewPracticeDto> AnswerAsync(Guid id, Guid questionId, InterviewAnswerDto input, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
