using System;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Controllers.ProfilePhotos;
using CareerPilot.Dtos.ProfilePhotos;
using CareerPilot.Security;
using CareerPilot.Services.ProfilePhotos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shouldly;
using Xunit;

namespace CareerPilot.ProfilePhotos;

/// <summary>The public read image tags use: cached briefly either way, never sniffed as anything but an image.</summary>
public class PhotoControllerTests : CareerPilotApplicationTestBase
{
    private const string CacheControl = "public, max-age=300";

    [Fact]
    public async Task A_photo_is_served_with_its_type_and_cache_headers()
    {
        await MyPhotoAppService.SetAsync(new ProfilePhotoUploadDto
        {
            File = File("photo.png", ProfilePhotoConstants.PngContentType, Convert.FromHexString("89504E470D0A1A0A").Pad(64))
        });
        var controller = CreateController();

        var result = await controller.GetUserAsync(TestUsers.Ayse.Id);

        result.ShouldBeOfType<FileStreamResult>().ContentType.ShouldBe(ProfilePhotoConstants.PngContentType);
        AssertHeaders(controller);
    }

    [Fact]
    public async Task A_missing_photo_is_not_found_and_cached_too()
    {
        var controller = CreateController();

        var result = await controller.GetCompanyAsync(Guid.NewGuid());

        result.ShouldBeOfType<NotFoundResult>();
        AssertHeaders(controller);
    }

    private PhotoController CreateController() => new(PhotoAppService)
    {
        ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
    };

    private static void AssertHeaders(ControllerBase controller)
    {
        controller.Response.Headers.CacheControl.ToString().ShouldBe(CacheControl);
        controller.Response.Headers.XContentTypeOptions.ToString().ShouldBe("nosniff");
    }
}
