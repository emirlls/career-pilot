using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Blobs;
using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Models.Documents;
using CareerPilot.Repositories.Matching;
using CareerPilot.Repositories.Talent;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Uow;

namespace CareerPilot.Managers.Talent;

/// <summary>
/// Keeps a company candidate's records and blobs consistent: resume copies are stored in the company's own blob
/// space, and erasing a candidate removes every record, vector and file of them for good.
/// </summary>
public class CandidateManager : DomainService
{
    private readonly IBlobContainer<CandidateDocumentContainer> _blobContainer;
    private readonly ICandidateRepository _candidateRepository;
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly ICandidateNoteRepository _candidateNoteRepository;
    private readonly IPipelineEntryRepository _pipelineEntryRepository;
    private readonly ICandidateEvaluationRepository _candidateEvaluationRepository;
    private readonly ITextEmbeddingRepository _textEmbeddingRepository;
    private readonly DocumentUploadProcessor _documentUploadProcessor;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public CandidateManager(
        IBlobContainer<CandidateDocumentContainer> blobContainer,
        ICandidateRepository candidateRepository,
        ICandidateResumeRepository candidateResumeRepository,
        ICandidateNoteRepository candidateNoteRepository,
        IPipelineEntryRepository pipelineEntryRepository,
        ICandidateEvaluationRepository candidateEvaluationRepository,
        ITextEmbeddingRepository textEmbeddingRepository,
        DocumentUploadProcessor documentUploadProcessor,
        IUnitOfWorkManager unitOfWorkManager
    )
    {
        _blobContainer = blobContainer;
        _candidateRepository = candidateRepository;
        _candidateResumeRepository = candidateResumeRepository;
        _candidateNoteRepository = candidateNoteRepository;
        _pipelineEntryRepository = pipelineEntryRepository;
        _candidateEvaluationRepository = candidateEvaluationRepository;
        _textEmbeddingRepository = textEmbeddingRepository;
        _documentUploadProcessor = documentUploadProcessor;
        _unitOfWorkManager = unitOfWorkManager;
    }

    /// <summary>Stores a new resume version (PDF/DOCX, checked by content) and queues its analysis.</summary>
    public async Task<CandidateResume> UploadResumeAsync(
        Candidate candidate,
        string? fileName,
        Stream content,
        Guid uploadedByUserId,
        CancellationToken cancellationToken = default
    )
    {
        candidate.EnsureActive();
        var processed = await _documentUploadProcessor.ProcessAsync(fileName, content, cancellationToken);
        var version = await _candidateResumeRepository.GetLatestVersionAsync(candidate.Id, cancellationToken) + 1;
        var blobName = GuidGenerator.Create().ToString("N");
        var resume = new CandidateResume(
            GuidGenerator.Create(),
            candidate.TenantId!.Value,
            candidate.Id,
            version,
            processed.FileName,
            processed.Info.ContentType,
            blobName,
            processed.Sha256,
            processed.Content.LongLength,
            uploadedByUserId,
            Clock.Now);

        await _blobContainer.SaveAsync(blobName, processed.Content, overrideExisting: false, cancellationToken);
        try
        {
            return await _candidateResumeRepository.InsertAsync(resume, autoSave: true, cancellationToken);
        }
        catch
        {
            await _blobContainer.DeleteAsync(blobName, cancellationToken);
            throw;
        }
    }

    /// <summary>Call inside the resume's tenant.</summary>
    public async Task<ResumeDocumentFile> GetFileAsync(CandidateResume resume, CancellationToken cancellationToken = default)
    {
        var content = await _blobContainer.GetAsync(resume.BlobName, cancellationToken);
        return new ResumeDocumentFile(content, resume.FileName, resume.ContentType);
    }

    /// <summary>Call inside the resume's tenant.</summary>
    public async Task<string> SaveExtractedTextAsync(CandidateResume resume, string text, CancellationToken cancellationToken = default)
    {
        var blobName = $"{TalentConstants.ExtractedTextBlobPrefix}{resume.Id:N}";
        await _blobContainer.SaveAsync(blobName, Encoding.UTF8.GetBytes(text), overrideExisting: true, cancellationToken);
        return blobName;
    }

    public async Task<string?> GetExtractedTextAsync(CandidateResume resume, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(resume.ExtractedTextBlobName))
        {
            return null;
        }

        var bytes = await _blobContainer.GetAllBytesOrNullAsync(resume.ExtractedTextBlobName, cancellationToken);
        return bytes is null ? null : Encoding.UTF8.GetString(bytes);
    }

    /// <summary>
    /// Erases the candidate: resumes and their files, vectors, notes (deleted ones too), pipeline entries with their
    /// history and evaluations, then the candidate itself. Only the content-free audit trail remains.
    /// </summary>
    public async Task EraseAsync(Candidate candidate, CancellationToken cancellationToken = default)
    {
        var resumes = await _candidateResumeRepository.GetListByCandidateAsync(candidate.Id, cancellationToken);
        var blobNames = new List<string>();
        foreach (var resume in resumes)
        {
            blobNames.Add(resume.BlobName);
            if (!string.IsNullOrWhiteSpace(resume.ExtractedTextBlobName))
            {
                blobNames.Add(resume.ExtractedTextBlobName);
            }

            await _textEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.CandidateResume, resume.Id, cancellationToken);
        }

        await _textEmbeddingRepository.DeleteAllOwnedAsync(candidate.Id, cancellationToken);
        await _candidateResumeRepository.DeleteManyAsync(resumes, autoSave: true, cancellationToken);
        await _candidateNoteRepository.HardDeleteByCandidateAsync(candidate.Id, cancellationToken);
        await _candidateEvaluationRepository.DeleteManyAsync(
            await _candidateEvaluationRepository.GetListByCandidateAsync(candidate.Id, cancellationToken), autoSave: true, cancellationToken);
        await _pipelineEntryRepository.DeleteManyAsync(
            await _pipelineEntryRepository.GetListByCandidateAsync(candidate.Id, cancellationToken), autoSave: true, cancellationToken);
        await _candidateRepository.HardDeleteAsync(candidate, autoSave: true, cancellationToken);

        DeleteBlobsAfterCommit(blobNames);
    }

    private void DeleteBlobsAfterCommit(IReadOnlyCollection<string> blobNames)
    {
        async Task DeleteBlobsAsync()
        {
            foreach (var blobName in blobNames.Distinct())
            {
                await _blobContainer.DeleteAsync(blobName);
            }
        }

        if (_unitOfWorkManager.Current is { } unitOfWork)
        {
            unitOfWork.OnCompleted(DeleteBlobsAsync);
            return;
        }

        DeleteBlobsAsync().GetAwaiter().GetResult();
    }
}
