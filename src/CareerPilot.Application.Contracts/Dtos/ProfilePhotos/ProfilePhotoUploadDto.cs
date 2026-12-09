using Volo.Abp.Content;

namespace CareerPilot.Dtos.ProfilePhotos;

/// <summary>A square photo or logo; only JPEG, PNG and WebP up to 512 KB are kept, recognized by their content.</summary>
public class ProfilePhotoUploadDto
{
    public IRemoteStreamContent File { get; set; } = default!;
}
