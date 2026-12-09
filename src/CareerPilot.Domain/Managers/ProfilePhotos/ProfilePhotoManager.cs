using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Blobs;
using CareerPilot.Constants;
using CareerPilot.Models.ProfilePhotos;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.ProfilePhotos;

/// <summary>
/// Stores one photo per user and one logo per company. Only JPEG, PNG and WebP are kept, recognized by their first
/// bytes rather than by a name or a declared type, and the type served on read is derived the same way. Photos are
/// public and read without a company context, so every blob lives in the host scope and its owner is in its name.
/// </summary>
public class ProfilePhotoManager : DomainService
{
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] RiffSignature = "RIFF"u8.ToArray();
    private static readonly byte[] WebpSignature = "WEBP"u8.ToArray();
    private const int WebpSignatureOffset = 8;

    private readonly IBlobContainer<ProfilePhotoContainer> _blobContainer;

    public ProfilePhotoManager(IBlobContainer<ProfilePhotoContainer> blobContainer)
    {
        _blobContainer = blobContainer;
    }

    public Task SaveUserAsync(Guid userId, Stream content, CancellationToken cancellationToken = default) =>
        SaveAsync(UserBlobName(userId), content, cancellationToken);

    public Task<ProfilePhotoFile?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        GetAsync(UserBlobName(userId), cancellationToken);

    public Task<bool> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        DeleteAsync(UserBlobName(userId), cancellationToken);

    public Task SaveCompanyAsync(Guid tenantId, Stream content, CancellationToken cancellationToken = default) =>
        SaveAsync(CompanyBlobName(tenantId), content, cancellationToken);

    public Task<ProfilePhotoFile?> GetCompanyAsync(Guid tenantId, CancellationToken cancellationToken = default) =>
        GetAsync(CompanyBlobName(tenantId), cancellationToken);

    public Task<bool> DeleteCompanyAsync(Guid tenantId, CancellationToken cancellationToken = default) =>
        DeleteAsync(CompanyBlobName(tenantId), cancellationToken);

    private async Task SaveAsync(string blobName, Stream content, CancellationToken cancellationToken)
    {
        var bytes = await ReadAtMostAsync(content, ProfilePhotoConstants.MaxSizeInBytes + 1, cancellationToken);
        if (bytes.Length > ProfilePhotoConstants.MaxSizeInBytes)
        {
            throw new BusinessException(ExceptionCodes.ProfilePhoto.TooLarge);
        }

        if (DetectContentType(bytes) is null)
        {
            throw new BusinessException(ExceptionCodes.ProfilePhoto.InvalidImage);
        }

        using (CurrentTenant.Change(null))
        {
            await _blobContainer.SaveAsync(blobName, bytes, overrideExisting: true, cancellationToken);
        }
    }

    private async Task<ProfilePhotoFile?> GetAsync(string blobName, CancellationToken cancellationToken)
    {
        byte[]? bytes;
        using (CurrentTenant.Change(null))
        {
            bytes = await _blobContainer.GetAllBytesOrNullAsync(blobName, cancellationToken);
        }

        var contentType = bytes is null ? null : DetectContentType(bytes);
        return contentType is null ? null : new ProfilePhotoFile(new MemoryStream(bytes!, writable: false), contentType);
    }

    private async Task<bool> DeleteAsync(string blobName, CancellationToken cancellationToken)
    {
        using (CurrentTenant.Change(null))
        {
            return await _blobContainer.DeleteAsync(blobName, cancellationToken);
        }
    }

    private static async Task<byte[]> ReadAtMostAsync(Stream content, int limit, CancellationToken cancellationToken)
    {
        var buffer = new byte[limit];
        var total = 0;
        int read;
        while (total < limit && (read = await content.ReadAsync(buffer.AsMemory(total, limit - total), cancellationToken)) > 0)
        {
            total += read;
        }

        return buffer.AsSpan(0, total).ToArray();
    }

    private static string? DetectContentType(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(JpegSignature))
        {
            return ProfilePhotoConstants.JpegContentType;
        }

        if (bytes.StartsWith(PngSignature))
        {
            return ProfilePhotoConstants.PngContentType;
        }

        var isWebp = bytes.StartsWith(RiffSignature)
                     && bytes.Length >= WebpSignatureOffset + WebpSignature.Length
                     && bytes.Slice(WebpSignatureOffset, WebpSignature.Length).SequenceEqual(WebpSignature);
        return isWebp ? ProfilePhotoConstants.WebpContentType : null;
    }

    private static string UserBlobName(Guid userId) => $"{ProfilePhotoConstants.UserBlobPrefix}/{userId:N}";

    private static string CompanyBlobName(Guid tenantId) => $"{ProfilePhotoConstants.CompanyBlobPrefix}/{tenantId:N}";
}
