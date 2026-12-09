using CareerPilot.Constants;
using Volo.Abp.BlobStoring;

namespace CareerPilot.Blobs;

/// <summary>
/// Blob container of user profile photos and company logos. Blobs are kept in the host scope, not under a company
/// tenant: a photo is public and read without a company context, so its owner is in the blob name instead.
/// </summary>
[BlobContainerName(ProfilePhotoConstants.ContainerName)]
public class ProfilePhotoContainer
{
}
