using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Blobs;
using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.Managers.Matching;
using CareerPilot.Models.Documents;
using CareerPilot.Repositories.Documents;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Services;
using Volo.Abp.Uow;

namespace CareerPilot.Managers.Documents;

/// <summary>
/// Keeps resume metadata and the blobs (original file, extracted text) consistent. Blobs are written before the
/// row and removed only after the unit of work commits, so a failed transaction never leaves a row without its file.
/// </summary>
public class ResumeDocumentManager : DomainService
{
    private readonly IBlobContainer<ResumeDocumentContainer> _blobContainer;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IResumeParseRepository _resumeParseRepository;
    private readonly DocumentUploadProcessor _documentUploadProcessor;
    private readonly JobMatchManager _jobMatchManager;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public ResumeDocumentManager(
        IBlobContainer<ResumeDocumentContainer> blobContainer,
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        DocumentUploadProcessor documentUploadProcessor,
        JobMatchManager jobMatchManager,
        IUnitOfWorkManager unitOfWorkManager
    )
    {
        _blobContainer = blobContainer;
        _resumeDocumentRepository = resumeDocumentRepository;
        _resumeParseRepository = resumeParseRepository;
        _documentUploadProcessor = documentUploadProcessor;
        _jobMatchManager = jobMatchManager;
        _unitOfWorkManager = unitOfWorkManager;
    }

    public async Task<ResumeDocument> UploadAsync(
        Guid userId,
        string? fileName,
        Stream content,
        CancellationToken cancellationToken = default
    )
    {
        var processed = await _documentUploadProcessor.ProcessAsync(fileName, content, cancellationToken);
        var blobName = GuidGenerator.Create().ToString("N");
        var document = new ResumeDocument(
            GuidGenerator.Create(),
            userId,
            processed.FileName,
            processed.Info.ContentType,
            blobName,
            processed.Sha256,
            processed.Content.LongLength,
            Clock.Now
        );
        if (await _resumeDocumentRepository.FindDefaultAsync(userId, cancellationToken) is null)
        {
            document.MarkAsDefault();
        }

        await _blobContainer.SaveAsync(blobName, processed.Content, overrideExisting: false, cancellationToken);
        try
        {
            return await _resumeDocumentRepository.InsertAsync(document, autoSave: true, cancellationToken);
        }
        catch
        {
            await _blobContainer.DeleteAsync(blobName, cancellationToken);
            throw;
        }
    }

    /// <summary>Makes the document the user's default resume; the previous default stops being one.</summary>
    public async Task<ResumeDocument> SetDefaultAsync(ResumeDocument document, CancellationToken cancellationToken = default)
    {
        if (document.IsDefault)
        {
            return document;
        }

        var current = await _resumeDocumentRepository.FindDefaultAsync(document.UserId, cancellationToken);
        if (current is not null)
        {
            // Saved first: the unique "one default per user" index must never see two defaults at once.
            current.ClearDefault();
            await _resumeDocumentRepository.UpdateAsync(current, autoSave: true, cancellationToken);
        }

        document.MarkAsDefault();
        return await _resumeDocumentRepository.UpdateAsync(document, autoSave: true, cancellationToken);
    }

    public async Task<ResumeDocumentFile> GetFileAsync(ResumeDocument document, CancellationToken cancellationToken = default)
    {
        var content = await _blobContainer.GetAsync(document.BlobName, cancellationToken);
        return new ResumeDocumentFile(content, document.FileName, document.ContentType);
    }

    /// <summary>
    /// Deletes the document with all of its parses, matches and embeddings; the blobs follow once the transaction commits.
    /// </summary>
    public async Task DeleteAsync(ResumeDocument document, CancellationToken cancellationToken = default)
    {
        await _jobMatchManager.DeleteForResumeDocumentAsync(document.Id, cancellationToken);

        var parses = await _resumeParseRepository.GetListByDocumentAsync(document.Id, cancellationToken);
        var blobNames = new List<string> { document.BlobName };
        foreach (var parse in parses)
        {
            if (!string.IsNullOrWhiteSpace(parse.ExtractedTextBlobName))
            {
                blobNames.Add(parse.ExtractedTextBlobName);
            }
        }

        await _resumeParseRepository.DeleteManyAsync(parses, autoSave: true, cancellationToken);
        await _resumeDocumentRepository.DeleteAsync(document, autoSave: true, cancellationToken);
        if (document.IsDefault)
        {
            await PromoteLatestAsDefaultAsync(document, cancellationToken);
        }

        DeleteBlobsAfterCommit(blobNames);
    }

    public async Task<string> SaveExtractedTextAsync(ResumeParse parse, string text, CancellationToken cancellationToken = default)
    {
        var blobName = $"{ResumeParseConstants.ExtractedTextBlobPrefix}{parse.Id:N}-v{parse.Version}";
        await _blobContainer.SaveAsync(blobName, Encoding.UTF8.GetBytes(text), overrideExisting: true, cancellationToken);
        return blobName;
    }

    public async Task<string?> GetExtractedTextAsync(ResumeParse parse, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(parse.ExtractedTextBlobName))
        {
            return null;
        }

        var bytes = await _blobContainer.GetAllBytesOrNullAsync(parse.ExtractedTextBlobName, cancellationToken);
        return bytes is null ? null : Encoding.UTF8.GetString(bytes);
    }

    private async Task PromoteLatestAsDefaultAsync(ResumeDocument deleted, CancellationToken cancellationToken)
    {
        var latest = await _resumeDocumentRepository.FindLatestOwnedAsync(deleted.UserId, deleted.Id, cancellationToken);
        if (latest is null)
        {
            return;
        }

        latest.MarkAsDefault();
        await _resumeDocumentRepository.UpdateAsync(latest, autoSave: true, cancellationToken);
    }

    private void DeleteBlobsAfterCommit(IReadOnlyCollection<string> blobNames)
    {
        async Task DeleteBlobsAsync()
        {
            foreach (var blobName in blobNames)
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
