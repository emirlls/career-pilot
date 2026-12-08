using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Blobs;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Enums;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Validation;
using Xunit;

namespace CareerPilot.Documents;

public class ResumeFlowTests : CareerPilotApplicationTestBase
{
    [Fact]
    public async Task An_uploaded_resume_is_parsed_reviewed_and_fills_the_empty_profile()
    {
        var document = await UploadResumeAsync();
        document.ContentType.ShouldBe(ResumeDocumentConstants.PdfContentType);

        var queued = await ResumeParseAppService.CreateAsync(document.Id);
        queued.Status.ShouldBe(ResumeParseStatus.Pending);
        queued.Version.ShouldBe(1);

        (await ResumeParseProcessor.ProcessNextAsync()).ShouldBeTrue();
        ResumeParsingProvider.LastContentType.ShouldBe(ResumeDocumentConstants.PdfContentType);

        var completed = await ResumeParseAppService.GetAsync(queued.Id);
        completed.Status.ShouldBe(ResumeParseStatus.Completed);
        completed.ExtractedText.ShouldBe(FakeResumeParsingProvider.ExtractedText);
        completed.Result!.Skills.Select(s => s.Name).ShouldBe(["C#", "PostgreSQL"]);

        await ResumeParseAppService.UpdateDraftAsync(queued.Id,
            new ResumeParseDraftUpdateDto(completed.Result with { Headline = "Senior Backend Developer" }));
        var approved = await ResumeParseAppService.ApproveAsync(queued.Id, new ResumeParseApproveDto(ApplyLanguages: false, SkillNames: ["postgresql"]));

        approved.Status.ShouldBe(ResumeParseStatus.Approved);
        approved.ProfileAppliedFields.ShouldContain(IndividualProfileConstants.AppliedFields.Headline);
        var profile = await IndividualProfileAppService.GetMineAsync();
        profile.FirstName.ShouldBe("Ayşe");
        profile.LastName.ShouldBe("Yılmaz");
        profile.Headline.ShouldBe("Senior Backend Developer");
        profile.Location.ShouldBe("İstanbul");
        profile.Experiences.Single().Company.ShouldBe("Acme");
        profile.Education.Single().Institution.ShouldBe("Boğaziçi Üniversitesi");
        profile.Skills.ShouldBe(["PostgreSQL"]);
        profile.Languages.ShouldBeEmpty();
        approved.ProfileAppliedFields.ShouldNotContain(IndividualProfileConstants.AppliedFields.Languages);
    }

    [Fact]
    public async Task A_document_the_ai_cannot_read_fails_without_retrying()
    {
        var document = await UploadResumeAsync();
        var parse = await ResumeParseAppService.CreateAsync(document.Id);
        ResumeParsingProvider.Enqueue(ResumeParsingResult.Failed(
            new AiServiceFailure(ExceptionCodes.LocalAiService.UnprocessableDocument, IsTransient: false)));

        await ResumeParseProcessor.ProcessNextAsync();

        var failed = await ResumeParseAppService.GetAsync(parse.Id);
        failed.Status.ShouldBe(ResumeParseStatus.Failed);
        failed.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.UnprocessableDocument);
        await Should.ThrowAsync<BusinessException>(ResumeParseAppService.ApproveAsync(parse.Id, new ResumeParseApproveDto()));
    }

    [Theory]
    [InlineData("cv.txt")]
    [InlineData("cv.exe")]
    public async Task Unsupported_files_are_rejected_at_the_input(string fileName)
    {
        await Should.ThrowAsync<AbpValidationException>(UploadResumeAsync(fileName));
    }

    [Fact]
    public async Task A_renamed_file_is_rejected_by_its_content()
    {
        var exception = await Should.ThrowAsync<BusinessException>(UploadResumeAsync("cv.pdf", TestDocuments.Executable));

        exception.Code.ShouldBe(ExceptionCodes.ResumeDocument.UnsupportedFormat);
        GetRequiredService<InMemoryBlobProvider>().Count.ShouldBe(0);
    }

    [Fact]
    public async Task The_original_file_is_downloaded_and_removed_with_the_document()
    {
        var document = await UploadResumeAsync("cv.docx", TestDocuments.Docx);
        document.ContentType.ShouldBe(ResumeDocumentConstants.DocxContentType);

        var file = await ResumeDocumentAppService.GetFileAsync(document.Id);
        using var copy = new MemoryStream();
        await file.GetStream().CopyToAsync(copy);
        copy.ToArray().ShouldBe(TestDocuments.Docx);

        await ResumeDocumentAppService.DeleteAsync(document.Id);
        await Should.ThrowAsync<BusinessException>(ResumeDocumentAppService.GetAsync(document.Id));
    }

    [Fact]
    public async Task Another_user_cannot_see_or_parse_the_resume()
    {
        var document = await UploadResumeAsync();

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            await AcceptAllConsentsAsync();
            (await Should.ThrowAsync<BusinessException>(ResumeDocumentAppService.GetAsync(document.Id)))
                .Code.ShouldBe(ExceptionCodes.ResumeDocument.NotFound);
            (await Should.ThrowAsync<BusinessException>(ResumeParseAppService.CreateAsync(document.Id)))
                .Code.ShouldBe(ExceptionCodes.ResumeDocument.NotFound);
            (await ResumeDocumentAppService.GetListAsync(new ResumeDocumentListInput())).TotalCount.ShouldBe(0);
        });
    }

    [Fact]
    public async Task The_first_resume_is_the_default_until_another_is_chosen_and_deleting_it_promotes_the_latest()
    {
        var first = await UploadResumeAsync();
        var second = await UploadResumeAsync("cv.docx", TestDocuments.Docx);
        first.IsDefault.ShouldBeTrue();
        second.IsDefault.ShouldBeFalse();

        var chosen = await ResumeDocumentAppService.SetDefaultAsync(second.Id);
        chosen.IsDefault.ShouldBeTrue();
        (await ResumeDocumentAppService.GetAsync(first.Id)).IsDefault.ShouldBeFalse();

        await ResumeDocumentAppService.DeleteAsync(second.Id);
        (await ResumeDocumentAppService.GetAsync(first.Id)).IsDefault.ShouldBeTrue();
    }
}
