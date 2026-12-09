using CareerPilot.Dtos.ProfilePhotos;
using FluentValidation;

namespace CareerPilot.Validations.ProfilePhotos;

/// <summary>Only the presence of the file is checked here; its type and size are decided from its content.</summary>
public class ProfilePhotoUploadDtoValidator : AbstractValidator<ProfilePhotoUploadDto>
{
    public ProfilePhotoUploadDtoValidator()
    {
        RuleFor(x => x.File).NotNull();
    }
}
