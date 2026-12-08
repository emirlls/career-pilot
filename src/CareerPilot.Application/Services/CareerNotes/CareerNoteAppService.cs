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
    private readonly ICareerNoteRepository _careerNoteRepository;
    private readonly IJobRepository _jobRepository;
    private readonly ITextEmbeddingRepository _textEmbeddingRepository;
    private readonly CareerNoteMapper _careerNoteMapper;

    public CareerNoteAppService(
        ICareerNoteRepository careerNoteRepository,
        IJobRepository jobRepository,
        ITextEmbeddingRepository textEmbeddingRepository,
        CareerNoteMapper careerNoteMapper
    )
    {
        _careerNoteRepository = careerNoteRepository;
        _jobRepository = jobRepository;
        _textEmbeddingRepository = textEmbeddingRepository;
        _careerNoteMapper = careerNoteMapper;
    }

    [Authorize(CareerNotePermissions.Manage)]
    public async Task<CareerNoteDto> CreateAsync(CareerNoteSaveDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        if (await _careerNoteRepository.GetOwnedCountAsync(userId, cancellationToken: cancellationToken) >= CareerNoteConstants.MaxNotesPerUser)
        {
            throw new BusinessException(ExceptionCodes.CareerNote.LimitReached);
        }

        await EnsureJobIsOwnedAsync(input.JobId, userId, cancellationToken);
        var note = new CareerNote(GuidGenerator.Create(), CurrentTenant.Id, userId, input.JobId, input.Title, input.Content);
        await _careerNoteRepository.InsertAsync(note, autoSave: true, cancellationToken);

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
        await _careerNoteRepository.UpdateAsync(note, autoSave: true, cancellationToken);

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
        var totalCount = await _careerNoteRepository.GetOwnedCountAsync(userId, input.JobId, filter, cancellationToken);
        var notes = await _careerNoteRepository.GetOwnedListAsync(
            userId, input.JobId, filter, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<CareerNoteDto>(totalCount, notes.Select(_careerNoteMapper.ToDto).ToList());
    }

    [Authorize(CareerNotePermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedAsync(id, CurrentUser.GetId(), cancellationToken);

        // The note is soft deleted; the vectors of its text are personal data and go for good.
        await _textEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.CareerNote, note.Id, cancellationToken);
        await _careerNoteRepository.DeleteAsync(note, autoSave: true, cancellationToken);
    }

    private async Task<CareerNote> GetOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return await _careerNoteRepository.FindOwnedAsync(id, userId, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.CareerNote.NotFound);
    }

    private async Task EnsureJobIsOwnedAsync(Guid? jobId, Guid userId, CancellationToken cancellationToken)
    {
        if (jobId.HasValue && await _jobRepository.FindPersonalAsync(jobId.Value, userId, cancellationToken) is null)
        {
            throw new BusinessException(ExceptionCodes.Job.NotFound);
        }
    }
}
