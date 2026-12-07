using System.IO.Compression;
using System.Security.Cryptography;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Documents;
using CareerPilot.Managers.Documents;
using CareerPilot.Repositories.Documents;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.Documents;

public class ResumeDocumentAppService : CareerPilotAppService, IResumeDocumentAppService
{
    private readonly IResumeDocumentRepository resumeDocumentRepository;
    private readonly ResumeDocumentStorageManager resumeDocumentStorageManager;
    private readonly IResumeParseRepository resumeParseRepository;

    public ResumeDocumentAppService(
        IResumeDocumentRepository resumeDocumentRepository,
        ResumeDocumentStorageManager resumeDocumentStorageManager,
        IResumeParseRepository resumeParseRepository)
    {
        this.resumeDocumentRepository = resumeDocumentRepository;
        this.resumeDocumentStorageManager = resumeDocumentStorageManager;
        this.resumeParseRepository = resumeParseRepository;
    }

    public async Task<ResumeDocumentDto> UploadAsync(
        string fileName,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        var safeFileName = Path.GetFileName(fileName);
        var extension = Path.GetExtension(safeFileName).ToLowerInvariant();
        if (safeFileName.Length > 255 || extension is not (".pdf" or ".docx"))
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFile);
        }

        await using var memoryStream = new MemoryStream();
        var buffer = new byte[81920];
        int bytesRead;
        while ((bytesRead = await content.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (memoryStream.Length + bytesRead > DocumentConstants.MaxResumeSizeInBytes)
            {
                throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFile);
            }

            await memoryStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
        }

        if (memoryStream.Length == 0)
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFile);
        }

        memoryStream.Position = 0;
        var signature = new byte[4];
        var read = await memoryStream.ReadAsync(signature, cancellationToken);
        var isPdf = extension == ".pdf" && read >= 4 && signature.AsSpan(0, 4).SequenceEqual("%PDF"u8);
        var isDocx = extension == ".docx" && read >= 4 && signature.AsSpan(0, 4).SequenceEqual("PK\u0003\u0004"u8);
        if (!isPdf && !isDocx)
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFile);
        }

        if (isDocx)
        {
            try
            {
                memoryStream.Position = 0;
                using var archive = new ZipArchive(memoryStream, ZipArchiveMode.Read, leaveOpen: true);
                if (archive.GetEntry("[Content_Types].xml") is null || archive.GetEntry("word/document.xml") is null)
                {
                    throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFile);
                }
            }
            catch (InvalidDataException)
            {
                throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFile);
            }
        }

        memoryStream.Position = 0;
        var blobName = GuidGenerator.Create().ToString("N");
        var sha256 = Convert.ToHexString(await SHA256.HashDataAsync(memoryStream, cancellationToken));
        memoryStream.Position = 0;
        var document = new ResumeDocument(
            GuidGenerator.Create(), CurrentUser.GetId(), safeFileName,
            isPdf ? DocumentConstants.PdfContentType : DocumentConstants.DocxContentType,
            blobName, sha256, memoryStream.Length, Clock.Now);

        await resumeDocumentStorageManager.SaveAsync(blobName, memoryStream, cancellationToken);
        try
        {
            await resumeDocumentRepository.InsertAsync(document, autoSave: true, cancellationToken);
        }
        catch
        {
            await resumeDocumentStorageManager.DeleteAsync(blobName, cancellationToken);
            throw;
        }

        return Map(document);
    }

    public async Task<IReadOnlyList<ResumeDocumentDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var documents = await resumeDocumentRepository.GetListOwnedAsync(CurrentUser.GetId(), cancellationToken);
        return documents.Select(Map).ToArray();
    }

    public async Task<ResumeDocumentDownload> DownloadMineAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var document = await resumeDocumentRepository.FindOwnedAsync(documentId, CurrentUser.GetId(), cancellationToken)
            ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
        var content = await resumeDocumentStorageManager.GetAsync(document.BlobName, cancellationToken);
        return new ResumeDocumentDownload(content, document.ContentType, document.FileName);
    }

    public async Task DeleteMineAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var document = await resumeDocumentRepository.FindOwnedAsync(documentId, CurrentUser.GetId(), cancellationToken)
            ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
        var parses = await resumeParseRepository.GetListOwnedByDocumentAsync(documentId, CurrentUser.GetId(), cancellationToken);
        foreach (var parse in parses)
        {
            if (!string.IsNullOrWhiteSpace(parse.ExtractedTextBlobName))
            {
                await resumeDocumentStorageManager.DeleteAsync(parse.ExtractedTextBlobName, cancellationToken);
            }
        }

        await resumeDocumentStorageManager.DeleteAsync(document.BlobName, cancellationToken);
        foreach (var parse in parses)
        {
            await resumeParseRepository.DeleteAsync(parse, autoSave: true, cancellationToken);
        }

        await resumeDocumentRepository.DeleteAsync(document, autoSave: true, cancellationToken);
    }

    private static ResumeDocumentDto Map(ResumeDocument document) => new(
        document.Id, document.FileName, document.ContentType, document.SizeInBytes, document.Sha256, document.UploadedAt);
}
