using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.CareerNotes;
using CareerPilot.Entities.CareerNotes;
using CareerPilot.Enums;
using CareerPilot.Permissions.CareerNotes;
using CareerPilot.Profiles.CareerNotes;
using CareerPilot.Repositories.CareerNotes;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Matching;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace CareerPilot.Services.CareerNotes;

[Authorize]
public class CareerNoteAppService : CareerPilotAppService, ICareerNoteAppService
{
    private readonly ICareerNoteRepository _iCareerNoteRepository;
    private readonly IJobRepository _iJobRepository;
    private readonly ITextEmbeddingRepository _iTextEmbeddingRepository;
    private readonly CareerNoteMapper _careerNoteMapper;

    public CareerNoteAppService(
        ICareerNoteRepository careerNoteRepository,
        IJobRepository jobRepository,
        ITextEmbeddingRepository textEmbeddingRepository,
        CareerNoteMapper careerNoteMapper
    )
    {
        _iCareerNoteRepository = careerNoteRepository;
        _iJobRepository = jobRepository;
        _iTextEmbeddingRepository = textEmbeddingRepository;
        _careerNoteMapper = careerNoteMapper;
    }

    [Authorize(CareerNotePermissions.Manage)]
    public async Task<CareerNoteDto> CreateAsync(CareerNoteSaveDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        if (await _iCareerNoteRepository.GetOwnedCountAsync(userId, cancellationToken: cancellationToken) >= CareerNoteConstants.MaxNotesPerUser)
        {
            throw new BusinessException(ExceptionCodes.CareerNote.LimitReached);
        }

        await EnsureJobIsOwnedAsync(input.JobId, userId, cancellationToken);
        var note = new CareerNote(GuidGenerator.Create(), CurrentTenant.Id, userId, input.JobId, input.Title, input.Content);
        await _iCareerNoteRepository.InsertAsync(note, autoSave: true, cancellationToken);

        return _careerNoteMapper.ToDto(note);
    }

    [Authorize(CareerNotePermissions.Manage)]
    public async Task<CareerNoteDto> UpdateAsync(Guid id, CareerNoteSaveDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var note = await GetOwnedAsync(id, userId, cancellationToken);
        await EnsureJobIsOwnedAsync(input.JobId, userId, cancellationToken);

        // The stored vectors of the old text are replaced the next time the assistant searches the notes.
        note.Update(input.JobId, input.Title, input.Content);
        await _iCareerNoteRepository.UpdateAsync(note, autoSave: true, cancellationToken);

        return _careerNoteMapper.ToDto(note);
    }

    [Authorize(CareerNotePermissions.Default)]
    public async Task<CareerNoteDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _careerNoteMapper.ToDto(await GetOwnedAsync(id, CurrentUser.GetId(), cancellationToken));
    }

    [Authorize(CareerNotePermissions.Default)]
    public async Task<PagedResultDto<CareerNoteDto>> GetListAsync(CareerNoteListInput input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var filter = string.IsNullOrWhiteSpace(input.Filter) ? null : input.Filter.Trim();
        var totalCount = await _iCareerNoteRepository.GetOwnedCountAsync(userId, input.JobId, filter, cancellationToken);
        var notes = await _iCareerNoteRepository.GetOwnedListAsync(
            userId, input.JobId, filter, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<CareerNoteDto>(totalCount, notes.Select(_careerNoteMapper.ToDto).ToList());
    }

    [Authorize(CareerNotePermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedAsync(id, CurrentUser.GetId(), cancellationToken);

        // The note is soft deleted; the vectors of its text are personal data and go for good.
        await _iTextEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.CareerNote, note.Id, cancellationToken);
        await _iCareerNoteRepository.DeleteAsync(note, autoSave: true, cancellationToken);
    }

    private async Task<CareerNote> GetOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return await _iCareerNoteRepository.FindOwnedAsync(id, userId, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.CareerNote.NotFound);
    }

    private async Task EnsureJobIsOwnedAsync(Guid? jobId, Guid userId, CancellationToken cancellationToken)
    {
        if (jobId.HasValue && await _iJobRepository.FindPersonalAsync(jobId.Value, userId, cancellationToken) is null)
        {
            throw new BusinessException(ExceptionCodes.Job.NotFound);
        }
    }
}
