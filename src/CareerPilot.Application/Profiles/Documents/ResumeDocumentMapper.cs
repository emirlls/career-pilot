using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Documents;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.Documents;

public class ResumeDocumentMapper : ITransientDependency
{
    public ResumeDocumentDto ToDto(ResumeDocument document)
    {
        return new ResumeDocumentDto(
            document.Id,
            document.FileName,
            document.ContentType,
            document.SizeInBytes,
            document.Sha256,
            document.CurrentParseVersion,
            document.IsDefault,
            document.UploadedAt
        );
    }
}
