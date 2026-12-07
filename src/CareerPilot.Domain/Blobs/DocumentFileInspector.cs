using System;
using System.IO;
using System.IO.Compression;
using CareerPilot.Constants;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Blobs;

public class DocumentFileInspector : IDocumentFileInspector, ISingletonDependency
{
    private static readonly byte[] PdfSignature = "%PDF"u8.ToArray();
    private static readonly byte[] ZipSignature = [0x50, 0x4B, 0x03, 0x04];

    public DocumentFileInfo? Inspect(byte[] content)
    {
        if (content.AsSpan().StartsWith(PdfSignature))
        {
            return DocumentFileInfo.Pdf;
        }

        return content.AsSpan().StartsWith(ZipSignature) && IsWordPackage(content) ? DocumentFileInfo.Docx : null;
    }

    /// <summary>A DOCX is a ZIP package with a content-type manifest and the main document part.</summary>
    private static bool IsWordPackage(byte[] content)
    {
        try
        {
            using var stream = new MemoryStream(content, writable: false);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
            return archive.GetEntry(ResumeDocumentConstants.DocxContentTypesEntry) is not null
                   && archive.GetEntry(ResumeDocumentConstants.DocxDocumentEntry) is not null;
        }
        catch (InvalidDataException)
        {
            return false;
        }
    }
}
