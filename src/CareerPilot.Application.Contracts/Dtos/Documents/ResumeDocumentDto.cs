using System;

namespace CareerPilot.Dtos.Documents;

public record ResumeDocumentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string Sha256,
    int CurrentParseVersion,
    DateTime UploadedAt
);
