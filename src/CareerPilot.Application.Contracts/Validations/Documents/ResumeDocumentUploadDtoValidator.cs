using System;
using System.IO;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using FluentValidation;

namespace CareerPilot.Validations.Documents;

/// <summary>
/// Rejects unsupported files before they are read: the extension must be a supported resume type and the declared
/// content type must match it. The content itself is checked again (signature, size) when the file is processed.
/// </summary>
public class ResumeDocumentUploadDtoValidator : AbstractValidator<ResumeDocumentUploadDto>
{
    public ResumeDocumentUploadDtoValidator()
    {
        RuleFor(x => x.File).NotNull();

        When(x => x.File is not null, () =>
        {
            RuleFor(x => x.File.FileName)
                .NotEmpty()
                .MaximumLength(ResumeDocumentConstants.FileNameMaxLength)
                .Must(HasSupportedExtension)
                .WithMessage($"Only {string.Join(", ", ResumeDocumentConstants.SupportedExtensions)} files are supported.");

            RuleFor(x => x.File.ContentType)
                .Must((dto, contentType) => IsAcceptableContentType(dto.File.FileName, contentType))
                .WithMessage("The content type does not match a supported resume file.");

            RuleFor(x => x.File.ContentLength)
                .InclusiveBetween(1, ResumeDocumentConstants.MaxSizeInBytes)
                .When(x => x.File.ContentLength.HasValue)
                .WithMessage($"The resume must be between 1 byte and {ResumeDocumentConstants.MaxSizeInMegabytes} MB.");
        });
    }

    private static bool HasSupportedExtension(string? fileName)
    {
        return GetExtension(fileName) is not null;
    }

    private static bool IsAcceptableContentType(string? fileName, string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType)
            || string.Equals(contentType, ResumeDocumentConstants.GenericBinaryContentType, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return GetExtension(fileName) switch
        {
            ResumeDocumentConstants.PdfExtension =>
                string.Equals(contentType, ResumeDocumentConstants.PdfContentType, StringComparison.OrdinalIgnoreCase),
            ResumeDocumentConstants.DocxExtension =>
                string.Equals(contentType, ResumeDocumentConstants.DocxContentType, StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static string? GetExtension(string? fileName)
    {
        var extension = Path.GetExtension(fileName ?? string.Empty);
        return ResumeDocumentConstants.SupportedExtensions
            .FirstOrDefault(supported => string.Equals(supported, extension, StringComparison.OrdinalIgnoreCase));
    }
}
