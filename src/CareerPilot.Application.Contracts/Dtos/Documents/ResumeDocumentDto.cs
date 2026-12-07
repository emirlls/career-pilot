namespace CareerPilot.Dtos.Documents;

public sealed record ResumeDocumentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string Sha256,
    DateTime UploadedAt);

public sealed record ResumeDocumentDownload(Stream Content, string ContentType, string FileName);
