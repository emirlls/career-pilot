namespace CareerPilot.Constants;

/// <summary>Profile photos of users and logos of companies: one small square image per owner.</summary>
public static class ProfilePhotoConstants
{
    public const string ContainerName = "profile-photos";

    public const string UserBlobPrefix = "users";
    public const string CompanyBlobPrefix = "companies";

    /// <summary>The browser sends a 256×256 re-encoded square; this leaves room for a detailed PNG.</summary>
    public const int MaxSizeInBytes = 512 * 1024;

    /// <summary>Multipart overhead allowed on top of the file itself.</summary>
    public const long RequestSizeLimitInBytes = MaxSizeInBytes + 64 * 1024;

    /// <summary>How long browsers keep a photo (or its absence) before asking again.</summary>
    public const int CacheMaxAgeSeconds = 300;

    public const string JpegContentType = "image/jpeg";
    public const string PngContentType = "image/png";
    public const string WebpContentType = "image/webp";
}
