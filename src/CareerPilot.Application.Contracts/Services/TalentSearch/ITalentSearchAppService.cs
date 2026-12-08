using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.TalentSearch;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.TalentSearch;

/// <summary>
/// Searches the current company's candidates with evidence. The order helps a person review candidates; it never
/// moves, rejects or hides anyone, and every result says what it could not check.
/// </summary>
public interface ITalentSearchAppService : IApplicationService
{
    Task<TalentSearchResultDto> SearchAsync(TalentSearchDto input, CancellationToken cancellationToken = default);

    Task<TalentSearchResultDto> SearchForJobAsync(Guid jobId, TalentJobSearchDto input, CancellationToken cancellationToken = default);
}
