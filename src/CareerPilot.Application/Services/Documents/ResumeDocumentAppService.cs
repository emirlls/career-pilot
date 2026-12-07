using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Documents;
using CareerPilot.Managers.Documents;
using CareerPilot.Permissions.Documents;
using CareerPilot.Profiles.Documents;
using CareerPilot.Repositories.Documents;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;
using Volo.Abp.Users;

namespace CareerPilot.Services.Documents;

[Authorize]
public class ResumeDocumentAppService : CareerPilotAppService, IResumeDocumentAppService
{
    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly ResumeDocumentMapper _resumeDocumentMapper;

    public ResumeDocumentAppService(
        IResumeDocumentRepository resumeDocumentRepository,
        ResumeDocumentManager resumeDocumentManager,
        ResumeDocumentMapper resumeDocumentMapper
    )
    {
        _iResumeDocumentRepository = resumeDocumentRepository;
        _resumeDocumentManager = resumeDocumentManager;
        _resumeDocumentMapper = resumeDocumentMapper;
    }

    [Authorize(ResumeDocumentPermissions.Upload)]
    public async Task<ResumeDocumentDto> UploadAsync(ResumeDocumentUploadDto input, CancellationToken cancellationToken = default)
    {
        await using var content = input.File.GetStream();
        var document = await _resumeDocumentManager.UploadAsync(CurrentUser.GetId(), input.File.FileName, content, cancellationToken);

        return _resumeDocumentMapper.ToDto(document);
    }

    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<PagedResultDto<ResumeDocumentDto>> GetListAsync(
        ResumeDocumentListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _iResumeDocumentRepository.GetOwnedCountAsync(userId, cancellationToken);
        var documents = await _iResumeDocumentRepository.GetOwnedListAsync(userId, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<ResumeDocumentDto>(totalCount, documents.Select(_resumeDocumentMapper.ToDto).ToList());
    }

    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<ResumeDocumentDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _resumeDocumentMapper.ToDto(await GetOwnedAsync(id, cancellationToken));
    }

    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<IRemoteStreamContent> GetFileAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await GetOwnedAsync(id, cancellationToken);
        var file = await _resumeDocumentManager.GetFileAsync(document, cancellationToken);

        return new RemoteStreamContent(file.Content, file.FileName, file.ContentType);
    }

    [Authorize(ResumeDocumentPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await GetOwnedAsync(id, cancellationToken);
        await _resumeDocumentManager.DeleteAsync(document, cancellationToken);
    }

    private async Task<ResumeDocument> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _iResumeDocumentRepository.FindOwnedAsync(id, CurrentUser.GetId(), cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
    }
}
