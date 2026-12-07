using CareerPilot.Constants;
using Volo.Abp.BlobStoring;

namespace CareerPilot.Blobs;

/// <summary>Blob container holding the original resume files and the text extracted from them.</summary>
[BlobContainerName(ResumeDocumentConstants.ContainerName)]
public class ResumeDocumentContainer
{
}
