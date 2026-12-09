using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Managers.ProfilePhotos;
using Shouldly;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Xunit;

namespace CareerPilot.ProfilePhotos;

public class ProfilePhotoManagerTests : CareerPilotApplicationTestBase
{
    private static readonly Guid UserId = Guid.Parse("d0000000-0000-0000-0000-000000000001");
    private static readonly Guid CompanyId = Guid.Parse("c0000000-0000-0000-0000-0000000000aa");

    private ProfilePhotoManager Manager => GetRequiredService<ProfilePhotoManager>();

    public static TheoryData<string, string> ImageTypes => new()
    {
        { "FFD8FF", ProfilePhotoConstants.JpegContentType },
        { "89504E470D0A1A0A", ProfilePhotoConstants.PngContentType },
        { "52494646000000005745425056503820", ProfilePhotoConstants.WebpContentType },
    };

    public static TheoryData<byte[]> NotImages => new()
    {
        Encoding.ASCII.GetBytes("GIF89a").Pad(64),
        Encoding.ASCII.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>"),
        Encoding.ASCII.GetBytes("just some text, not an image at all"),
        Array.Empty<byte>(),
    };

    [Theory]
    [MemberData(nameof(ImageTypes))]
    public async Task Jpeg_png_and_webp_are_stored_and_read_back_with_their_type(string signature, string contentType)
    {
        var content = Convert.FromHexString(signature).Pad(64);

        await Manager.SaveUserAsync(UserId, new MemoryStream(content));

        var file = (await Manager.GetUserAsync(UserId)).ShouldNotBeNull();
        file.ContentType.ShouldBe(contentType);
        (await file.Content.GetAllBytesAsync()).ShouldBe(content);
    }

    [Theory]
    [MemberData(nameof(NotImages))]
    public async Task Other_files_are_rejected(byte[] content)
    {
        var error = await Should.ThrowAsync<BusinessException>(() => Manager.SaveUserAsync(UserId, new MemoryStream(content)));

        error.Code.ShouldBe(ExceptionCodes.ProfilePhoto.InvalidImage);
        (await Manager.GetUserAsync(UserId)).ShouldBeNull();
    }

    [Fact]
    public async Task The_size_limit_is_inclusive()
    {
        await Manager.SaveUserAsync(UserId, new MemoryStream(Jpeg(ProfilePhotoConstants.MaxSizeInBytes)));

        var error = await Should.ThrowAsync<BusinessException>(
            () => Manager.SaveUserAsync(UserId, new MemoryStream(Jpeg(ProfilePhotoConstants.MaxSizeInBytes + 1))));
        error.Code.ShouldBe(ExceptionCodes.ProfilePhoto.TooLarge);
    }

    [Fact]
    public async Task Saving_again_replaces_and_deleting_removes()
    {
        await Manager.SaveUserAsync(UserId, new MemoryStream(Jpeg(64)));
        var replacement = Jpeg(128);
        await Manager.SaveUserAsync(UserId, new MemoryStream(replacement));

        var file = (await Manager.GetUserAsync(UserId)).ShouldNotBeNull();
        (await file.Content.GetAllBytesAsync()).ShouldBe(replacement);

        (await Manager.DeleteUserAsync(UserId)).ShouldBeTrue();
        (await Manager.GetUserAsync(UserId)).ShouldBeNull();
        (await Manager.DeleteUserAsync(UserId)).ShouldBeFalse();
    }

    [Fact]
    public async Task A_company_logo_written_in_a_company_is_read_without_one()
    {
        using (GetRequiredService<ICurrentTenant>().Change(CompanyId))
        {
            await Manager.SaveCompanyAsync(CompanyId, new MemoryStream(Jpeg(64)));
        }

        (await Manager.GetCompanyAsync(CompanyId)).ShouldNotBeNull();
        (await Manager.GetUserAsync(CompanyId)).ShouldBeNull();
    }

    private static byte[] Jpeg(int length) => Convert.FromHexString("FFD8FF").Pad(length);
}

internal static class ByteArrayTestExtensions
{
    public static byte[] Pad(this byte[] start, int length)
    {
        var content = new byte[Math.Max(length, start.Length)];
        start.CopyTo(content, 0);
        return content;
    }
}
