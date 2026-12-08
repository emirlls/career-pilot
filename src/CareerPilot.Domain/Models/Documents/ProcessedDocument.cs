using CareerPilot.Blobs;

namespace CareerPilot.Models.Documents;

/// <summary>An uploaded resume that passed the size and type checks.</summary>
public sealed record ProcessedDocument(byte[] Content, DocumentFileInfo Info, string FileName, string Sha256);
