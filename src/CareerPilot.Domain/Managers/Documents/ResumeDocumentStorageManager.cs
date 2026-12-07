using CareerPilot.Entities.Documents;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Documents;

public sealed class ResumeDocumentStorageManager(
    IBlobContainer<ResumeDocumentBlobContainer> resumeDocumentBlobContainer) : DomainService
{
    public Task SaveAsync(string blobName, Stream content, CancellationToken cancellationToken = default) =>
        resumeDocumentBlobContainer.SaveAsync(blobName, content, overrideExisting: false, cancellationToken);

    public Task<Stream> GetAsync(string blobName, CancellationToken cancellationToken = default) =>
        resumeDocumentBlobContainer.GetAsync(blobName, cancellationToken);

    public Task DeleteAsync(string blobName, CancellationToken cancellationToken = default) =>
        resumeDocumentBlobContainer.DeleteAsync(blobName, cancellationToken);
}
