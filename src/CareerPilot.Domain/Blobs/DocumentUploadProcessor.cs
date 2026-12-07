using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Models.Documents;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Blobs;

/// <summary>
/// Reads an uploaded resume within its size limit and accepts it only when the file name claims a supported type
/// and the content really is that type, so a renamed executable or archive never reaches storage or the AI service.
/// </summary>
public class DocumentUploadProcessor : ITransientDependency
{
    private readonly IDocumentFileInspector _iDocumentFileInspector;

    public DocumentUploadProcessor(IDocumentFileInspector documentFileInspector)
    {
        _iDocumentFileInspector = documentFileInspector;
    }

    public async Task<ProcessedDocument> ProcessAsync(
        string? fileName,
        Stream content,
        CancellationToken cancellationToken = default
    )
    {
        var safeFileName = GetSafeFileName(fileName);
        var claimedType = DocumentFileInfo.FromFileName(safeFileName) ?? throw UnsupportedFormat();

        var bytes = await ReadWithLimitAsync(content, cancellationToken);
        if (bytes.Length == 0)
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.Empty);
        }

        var actualType = _iDocumentFileInspector.Inspect(bytes);
        if (actualType != claimedType)
        {
            throw UnsupportedFormat();
        }

        var sha256 = Convert.ToHexString(SHA256.HashData(bytes));
        return new ProcessedDocument(bytes, actualType, safeFileName, sha256);
    }

    private static string GetSafeFileName(string? fileName)
    {
        var safeFileName = Path.GetFileName(fileName ?? string.Empty).Trim();
        if (safeFileName.Length == 0 || safeFileName.Length > ResumeDocumentConstants.FileNameMaxLength)
        {
            throw new BusinessException(ExceptionCodes.ResumeDocument.InvalidFileName);
        }

        return safeFileName;
    }

    private static async Task<byte[]> ReadWithLimitAsync(Stream content, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[ResumeDocumentConstants.ReadBufferSize];
        int read;

        while ((read = await content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > ResumeDocumentConstants.MaxSizeInBytes)
            {
                throw new BusinessException(ExceptionCodes.ResumeDocument.TooLarge)
                    .WithData(ExceptionDataKeys.MaxSizeInMegabytes, ResumeDocumentConstants.MaxSizeInMegabytes);
            }

            await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
        }

        return buffer.ToArray();
    }

    private static BusinessException UnsupportedFormat()
    {
        return new BusinessException(ExceptionCodes.ResumeDocument.UnsupportedFormat)
            .WithData(ExceptionDataKeys.SupportedExtensions, string.Join(", ", ResumeDocumentConstants.SupportedExtensions));
    }
}
