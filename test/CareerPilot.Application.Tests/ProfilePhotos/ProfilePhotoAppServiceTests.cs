using System;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Dtos.ProfilePhotos;
using CareerPilot.Enums;
using CareerPilot.Security;
using CareerPilot.Talent;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.ProfilePhotos;

public class ProfilePhotoAppServiceTests : TalentTestBase
{
    [Fact]
    public async Task A_user_sets_and_removes_their_photo()
    {
        await MyPhotoAppService.SetAsync(Photo());
        (await PhotoAppService.GetUserAsync(TestUsers.Ayse.Id)).ShouldNotBeNull().ContentType
            .ShouldBe(ProfilePhotoConstants.JpegContentType);

        await MyPhotoAppService.DeleteAsync();

        (await PhotoAppService.GetUserAsync(TestUsers.Ayse.Id)).ShouldBeNull();
    }

    [Fact]
    public async Task Only_the_owner_changes_the_company_logo()
    {
        await JoinAsync(CompanyA, TestUsers.Mehmet, CompanyRole.Owner);

        using (InCompany(CompanyA))
        {
            var error = await Should.ThrowAsync<BusinessException>(() => CompanyPhotoAppService.SetAsync(Photo()));
            error.Code.ShouldBe(ExceptionCodes.CompanyMembership.OwnerRequired);

            using (LoginAs(TestUsers.Mehmet))
            {
                await CompanyPhotoAppService.SetAsync(Photo());
            }
        }

        (await PhotoAppService.GetCompanyAsync(CompanyA)).ShouldNotBeNull();
        (await PhotoAppService.GetCompanyAsync(CompanyB)).ShouldBeNull();
    }

    [Fact]
    public async Task The_company_logo_needs_a_company()
    {
        var error = await Should.ThrowAsync<BusinessException>(() => CompanyPhotoAppService.SetAsync(Photo()));

        error.Code.ShouldBe(ExceptionCodes.CompanyInvitation.TenantRequired);
    }

    [Fact]
    public async Task Deleting_personal_data_removes_the_photo()
    {
        await MyPhotoAppService.SetAsync(Photo());

        var summary = await MyAccountAppService.DeletePersonalDataAsync(
            new PersonalDataDeletionRequestDto(MyAccountConstants.DeletionConfirmation));

        summary.ProfilePhoto.ShouldBeTrue();
        (await PhotoAppService.GetUserAsync(TestUsers.Ayse.Id)).ShouldBeNull();
    }

    private static ProfilePhotoUploadDto Photo() =>
        new() { File = File("photo.jpg", ProfilePhotoConstants.JpegContentType, Convert.FromHexString("FFD8FF").Pad(256)) };
}
