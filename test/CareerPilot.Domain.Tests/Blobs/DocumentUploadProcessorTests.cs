using System.IO;
using System.Threading.Tasks;
using CareerPilot.Blobs;
using CareerPilot.Constants;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Blobs;

public class DocumentUploadProcessorTests
{
    private readonly DocumentUploadProcessor _documentUploadProcessor = new(new DocumentFileInspector());

    private Task<Models.Documents.ProcessedDocument> ProcessAsync(string? fileName, byte[] content)
    {
        return _documentUploadProcessor.ProcessAsync(fileName, new MemoryStream(content));
    }

    [Fact]
    public async Task A_valid_resume_is_accepted_with_its_hash_and_real_type()
    {
        var processed = await ProcessAsync("../../cv.docx", TestDocuments.Docx);

        processed.FileName.ShouldBe("cv.docx");
        processed.Info.ShouldBe(DocumentFileInfo.Docx);
        processed.Sha256.Length.ShouldBe(ResumeDocumentConstants.Sha256Length);
    }

    [Theory]
    [InlineData("cv.txt")]
    [InlineData("cv.doc")]
    [InlineData("cv.pdf.exe")]
    public async Task Unsupported_extensions_are_rejected(string fileName)
    {
        var exception = await Should.ThrowAsync<BusinessException>(ProcessAsync(fileName, TestDocuments.Pdf));

        exception.Code.ShouldBe(ExceptionCodes.ResumeDocument.UnsupportedFormat);
    }

    [Fact]
    public async Task Content_that_does_not_match_the_extension_is_rejected()
    {
        var renamedZip = await Should.ThrowAsync<BusinessException>(ProcessAsync("cv.docx", TestDocuments.Zip));
        var renamedExecutable = await Should.ThrowAsync<BusinessException>(ProcessAsync("cv.pdf", TestDocuments.Executable));
        var docxAsPdf = await Should.ThrowAsync<BusinessException>(ProcessAsync("cv.pdf", TestDocuments.Docx));

        renamedZip.Code.ShouldBe(ExceptionCodes.ResumeDocument.UnsupportedFormat);
        renamedExecutable.Code.ShouldBe(ExceptionCodes.ResumeDocument.UnsupportedFormat);
        docxAsPdf.Code.ShouldBe(ExceptionCodes.ResumeDocument.UnsupportedFormat);
    }

    [Fact]
    public async Task Empty_and_oversized_files_are_rejected()
    {
        var empty = await Should.ThrowAsync<BusinessException>(ProcessAsync("cv.pdf", []));
        var oversized = new byte[ResumeDocumentConstants.MaxSizeInBytes + 1];
        TestDocuments.Pdf.CopyTo(oversized, 0);
        var tooLarge = await Should.ThrowAsync<BusinessException>(ProcessAsync("cv.pdf", oversized));

        empty.Code.ShouldBe(ExceptionCodes.ResumeDocument.Empty);
        tooLarge.Code.ShouldBe(ExceptionCodes.ResumeDocument.TooLarge);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("folder/")]
    public async Task Missing_file_names_are_rejected(string? fileName)
    {
        var exception = await Should.ThrowAsync<BusinessException>(ProcessAsync(fileName, TestDocuments.Pdf));

        exception.Code.ShouldBe(ExceptionCodes.ResumeDocument.InvalidFileName);
    }
}
