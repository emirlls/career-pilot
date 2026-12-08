using System.IO;

namespace CareerPilot.Models.Documents;

public sealed record ResumeDocumentFile(Stream Content, string FileName, string ContentType);
