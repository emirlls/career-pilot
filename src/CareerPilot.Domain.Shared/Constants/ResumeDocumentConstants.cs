using System.Collections.Generic;

namespace CareerPilot.Constants;

public static class ResumeDocumentConstants
{
    public const string ContainerName = "resume-documents";

    public const int MaxSizeInMegabytes = 10;
    public const long MaxSizeInBytes = MaxSizeInMegabytes * 1024L * 1024L;

    /// <summary>Multipart overhead allowed on top of the file itself.</summary>
    public const long RequestSizeLimitInBytes = MaxSizeInBytes + 1024L * 1024L;

    public const int FileNameMaxLength = 255;
    public const int ContentTypeMaxLength = 100;
    public const int BlobNameMaxLength = 100;
    public const int Sha256Length = 64;
    public const int ReadBufferSize = 81_920;

    public const string PdfExtension = ".pdf";
    public const string DocxExtension = ".docx";
    public const string PdfContentType = "application/pdf";
    public const string DocxContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    /// <summary>Generic type some clients send for any binary file; the real type is then decided from the content.</summary>
    public const string GenericBinaryContentType = "application/octet-stream";

    public const string DocxContentTypesEntry = "[Content_Types].xml";
    public const string DocxDocumentEntry = "word/document.xml";

    public static IReadOnlyList<string> SupportedExtensions { get; } = [PdfExtension, DocxExtension];

    public static IReadOnlyList<string> SupportedContentTypes { get; } = [PdfContentType, DocxContentType];
}
