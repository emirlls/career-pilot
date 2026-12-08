using CareerPilot.Constants;
using Volo.Abp.BlobStoring;

namespace CareerPilot.Blobs;

/// <summary>
/// Blob container of company candidates' resume copies and their extracted text. It is multi-tenant: blobs are kept
/// under the company tenant, apart from personal resumes and from other companies.
/// </summary>
[BlobContainerName(TalentConstants.ContainerName)]
public class CandidateDocumentContainer
{
}
