using System;

namespace CareerPilot.Dtos.Platform;

public record PlatformResumeDocumentDto(Guid Id, string FileName, long SizeInBytes, DateTime UploadedAt, bool IsDefault);
