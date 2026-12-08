using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Documents;
using CareerPilot.Enums;
using CareerPilot.Managers.Consents;
using CareerPilot.Managers.Documents;
using CareerPilot.Managers.IndividualProfiles;
using CareerPilot.Permissions.Documents;
using CareerPilot.Profiles.Documents;
using CareerPilot.Repositories.Documents;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.Documents;

[Authorize]
public class ResumeParseAppService : CareerPilotAppService, IResumeParseAppService
{
    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly IResumeParseRepository _iResumeParseRepository;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly IndividualProfileManager _individualProfileManager;
    private readonly ConsentManager _consentManager;
    private readonly ResumeParseMapper _resumeParseMapper;
    private readonly IValidator<ParsedResumeDto> _iParsedResumeValidator;

    public ResumeParseAppService(
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        ResumeDocumentManager resumeDocumentManager,
        IndividualProfileManager individualProfileManager,
        ConsentManager consentManager,
        ResumeParseMapper resumeParseMapper,
        IValidator<ParsedResumeDto> parsedResumeValidator
    )
    {
        _iResumeDocumentRepository = resumeDocumentRepository;
        _iResumeParseRepository = resumeParseRepository;
        _resumeDocumentManager = resumeDocumentManager;
        _individualProfileManager = individualProfileManager;
        _consentManager = consentManager;
        _resumeParseMapper = resumeParseMapper;
        _iParsedResumeValidator = parsedResumeValidator;
    }

    [Authorize(ResumeDocumentPermissions.Parse)]
    public async Task<ResumeParseDto> CreateAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var document = await _iResumeDocumentRepository.FindOwnedAsync(resumeDocumentId, userId, cancellationToken)
                       ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);

        var parse = new ResumeParse(GuidGenerator.Create(), document.Id, userId, document.StartNextParseVersion(), Clock.Now);
        await _iResumeDocumentRepository.UpdateAsync(document, cancellationToken: cancellationToken);
        await _iResumeParseRepository.InsertAsync(parse, autoSave: true, cancellationToken);

        return _resumeParseMapper.ToDto(parse, extractedText: null);
    }

    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<ResumeParseDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await ToDtoAsync(await GetOwnedAsync(id, cancellationToken), cancellationToken);
    }

    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<List<ResumeParseSummaryDto>> GetListAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
    {
        var parses = await _iResumeParseRepository.GetOwnedListByDocumentAsync(resumeDocumentId, CurrentUser.GetId(), cancellationToken);
        return parses.Select(_resumeParseMapper.ToSummaryDto).ToList();
    }

    [Authorize(ResumeDocumentPermissions.Parse)]
    public async Task<ResumeParseDto> UpdateDraftAsync(
        Guid id,
        ResumeParseDraftUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var parse = await GetOwnedAsync(id, cancellationToken);
        parse.UpdateDraft(_resumeParseMapper.SerializeResult(input.Result));
        await _iResumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);

        return await ToDtoAsync(parse, cancellationToken);
    }

    [Authorize(ResumeDocumentPermissions.Parse)]
    public async Task<ResumeParseDto> ApproveAsync(Guid id, ResumeParseApproveDto input, CancellationToken cancellationToken = default)
    {
        var parse = await GetOwnedAsync(id, cancellationToken);
        var result = _resumeParseMapper.DeserializeResult(parse.ParsedResultJson)
                     ?? throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);

        // The model's output is validated again here: an unedited draft has never been through the input validators.
        var validation = await _iParsedResumeValidator.ValidateAsync(result, cancellationToken);
        if (!validation.IsValid)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
        }

        var appliedFields = await _individualProfileManager.ApplyResumeDataAsync(
            CurrentUser.GetId(), _resumeParseMapper.ToProfileImport(result, input), cancellationToken);
        parse.Approve(Clock.Now, appliedFields);
        await _iResumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);

        return await ToDtoAsync(parse, cancellationToken);
    }

    private async Task<ResumeParse> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _iResumeParseRepository.FindOwnedAsync(id, CurrentUser.GetId(), cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.ResumeParse.NotFound);
    }

    private async Task<ResumeParseDto> ToDtoAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        var extractedText = await _resumeDocumentManager.GetExtractedTextAsync(parse, cancellationToken);
        return _resumeParseMapper.ToDto(parse, extractedText);
    }
}
