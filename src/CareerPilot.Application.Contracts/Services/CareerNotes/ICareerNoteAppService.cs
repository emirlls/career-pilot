using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.CareerNotes;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.CareerNotes;

public interface ICareerNoteAppService : IApplicationService
{
    Task<CareerNoteDto> CreateAsync(CareerNoteSaveDto input, CancellationToken cancellationToken = default);

    Task<CareerNoteDto> UpdateAsync(Guid id, CareerNoteSaveDto input, CancellationToken cancellationToken = default);

    Task<CareerNoteDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<CareerNoteDto>> GetListAsync(CareerNoteListInput input, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
