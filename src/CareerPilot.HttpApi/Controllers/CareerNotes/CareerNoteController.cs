using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.CareerNotes;
using CareerPilot.Permissions.CareerNotes;
using CareerPilot.Services.CareerNotes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.CareerNotes;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class CareerNoteController : CareerPilotController, ICareerNoteAppService
{
    private readonly ICareerNoteAppService _careerNoteAppService;

    public CareerNoteController(ICareerNoteAppService careerNoteAppService)
    {
        _careerNoteAppService = careerNoteAppService;
    }

    /// <summary>A private note; the career assistant may search and cite it.</summary>
    [HttpPost("career-notes")]
    [Authorize(CareerNotePermissions.Manage)]
    public async Task<CareerNoteDto> CreateAsync(CareerNoteSaveDto input, CancellationToken cancellationToken = default)
        => await _careerNoteAppService.CreateAsync(input, cancellationToken);

    [HttpPut("career-notes/{id:guid}")]
    [Authorize(CareerNotePermissions.Manage)]
    public async Task<CareerNoteDto> UpdateAsync(Guid id, CareerNoteSaveDto input, CancellationToken cancellationToken = default)
        => await _careerNoteAppService.UpdateAsync(id, input, cancellationToken);

    [HttpGet("career-notes/{id:guid}")]
    [Authorize(CareerNotePermissions.Default)]
    public async Task<CareerNoteDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _careerNoteAppService.GetAsync(id, cancellationToken);

    /// <summary>The current user's notes, newest first; optionally of one job or containing a text.</summary>
    [HttpGet("career-notes")]
    [Authorize(CareerNotePermissions.Default)]
    public async Task<PagedResultDto<CareerNoteDto>> GetListAsync(
        [FromQuery] CareerNoteListInput input,
        CancellationToken cancellationToken = default)
        => await _careerNoteAppService.GetListAsync(input, cancellationToken);

    [HttpDelete("career-notes/{id:guid}")]
    [Authorize(CareerNotePermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _careerNoteAppService.DeleteAsync(id, cancellationToken);
}
