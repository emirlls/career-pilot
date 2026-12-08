using System;

namespace CareerPilot.Dtos.Platform;

public record PlatformCandidateResumeDto(Guid Id, int Version, string FileName, long SizeInBytes, DateTime UploadedAt);
