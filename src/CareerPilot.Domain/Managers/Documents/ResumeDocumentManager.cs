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
    private readonly IBlobContainer<ResumeDocumentContainer> _iBlobContainer;
    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly IResumeParseRepository _iResumeParseRepository;
    private readonly DocumentUploadProcessor _documentUploadProcessor;
    private readonly JobMatchManager _jobMatchManager;
    private readonly IUnitOfWorkManager _iUnitOfWorkManager;

    public ResumeDocumentManager(
        IBlobContainer<ResumeDocumentContainer> blobContainer,
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        DocumentUploadProcessor documentUploadProcessor,
        JobMatchManager jobMatchManager,
        IUnitOfWorkManager unitOfWorkManager
    )
    {
        _iBlobContainer = blobContainer;
        _iResumeDocumentRepository = resumeDocumentRepository;
        _iResumeParseRepository = resumeParseRepository;
        _documentUploadProcessor = documentUploadProcessor;
        _jobMatchManager = jobMatchManager;
        _iUnitOfWorkManager = unitOfWorkManager;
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
        if (await _iResumeDocumentRepository.FindDefaultAsync(userId, cancellationToken) is null)
        {
            document.MarkAsDefault();
        }

        await _iBlobContainer.SaveAsync(blobName, processed.Content, overrideExisting: false, cancellationToken);
        try
        {
            return await _iResumeDocumentRepository.InsertAsync(document, autoSave: true, cancellationToken);
        }
        catch
        {
            await _iBlobContainer.DeleteAsync(blobName, cancellationToken);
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

        var current = await _iResumeDocumentRepository.FindDefaultAsync(document.UserId, cancellationToken);
        if (current is not null)
        {
            // Saved first: the unique "one default per user" index must never see two defaults at once.
            current.ClearDefault();
            await _iResumeDocumentRepository.UpdateAsync(current, autoSave: true, cancellationToken);
        }

        document.MarkAsDefault();
        return await _iResumeDocumentRepository.UpdateAsync(document, autoSave: true, cancellationToken);
    }

    public async Task<ResumeDocumentFile> GetFileAsync(ResumeDocument document, CancellationToken cancellationToken = default)
    {
        var content = await _iBlobContainer.GetAsync(document.BlobName, cancellationToken);
        return new ResumeDocumentFile(content, document.FileName, document.ContentType);
    }

    /// <summary>
    /// Deletes the document with all of its parses, matches and embeddings; the blobs follow once the transaction commits.
    /// </summary>
    public async Task DeleteAsync(ResumeDocument document, CancellationToken cancellationToken = default)
    {
        await _jobMatchManager.DeleteForResumeDocumentAsync(document.Id, cancellationToken);

        var parses = await _iResumeParseRepository.GetListByDocumentAsync(document.Id, cancellationToken);
        var blobNames = new List<string> { document.BlobName };
        foreach (var parse in parses)
        {
            if (!string.IsNullOrWhiteSpace(parse.ExtractedTextBlobName))
            {
                blobNames.Add(parse.ExtractedTextBlobName);
            }
        }

        await _iResumeParseRepository.DeleteManyAsync(parses, autoSave: true, cancellationToken);
        await _iResumeDocumentRepository.DeleteAsync(document, autoSave: true, cancellationToken);
        if (document.IsDefault)
        {
            await PromoteLatestAsDefaultAsync(document, cancellationToken);
        }

        DeleteBlobsAfterCommit(blobNames);
    }

    public async Task<string> SaveExtractedTextAsync(ResumeParse parse, string text, CancellationToken cancellationToken = default)
    {
        var blobName = $"{ResumeParseConstants.ExtractedTextBlobPrefix}{parse.Id:N}-v{parse.Version}";
        await _iBlobContainer.SaveAsync(blobName, Encoding.UTF8.GetBytes(text), overrideExisting: true, cancellationToken);
        return blobName;
    }

    public async Task<string?> GetExtractedTextAsync(ResumeParse parse, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(parse.ExtractedTextBlobName))
        {
            return null;
        }

        var bytes = await _iBlobContainer.GetAllBytesOrNullAsync(parse.ExtractedTextBlobName, cancellationToken);
        return bytes is null ? null : Encoding.UTF8.GetString(bytes);
    }

    private async Task PromoteLatestAsDefaultAsync(ResumeDocument deleted, CancellationToken cancellationToken)
    {
        var latest = await _iResumeDocumentRepository.FindLatestOwnedAsync(deleted.UserId, deleted.Id, cancellationToken);
        if (latest is null)
        {
            return;
        }

        latest.MarkAsDefault();
        await _iResumeDocumentRepository.UpdateAsync(latest, autoSave: true, cancellationToken);
    }

    private void DeleteBlobsAfterCommit(IReadOnlyCollection<string> blobNames)
    {
        async Task DeleteBlobsAsync()
        {
            foreach (var blobName in blobNames)
            {
                await _iBlobContainer.DeleteAsync(blobName);
            }
        }

        if (_iUnitOfWorkManager.Current is { } unitOfWork)
        {
            unitOfWork.OnCompleted(DeleteBlobsAsync);
            return;
        }

        DeleteBlobsAsync().GetAwaiter().GetResult();
    }
}
