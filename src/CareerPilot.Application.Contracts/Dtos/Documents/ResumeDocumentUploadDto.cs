using Volo.Abp.Content;

namespace CareerPilot.Dtos.Documents;

/// <summary>A resume upload; only PDF and DOCX files are accepted and the content must match the extension.</summary>
public class ResumeDocumentUploadDto
{
    public IRemoteStreamContent File { get; set; } = default!;
}
