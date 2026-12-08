using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.Documents;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using FluentValidation;
using Shouldly;
using Xunit;

namespace CareerPilot.Validations;

public class ValidatorTests : CareerPilotApplicationTestBase
{
    private async Task<bool> IsValidAsync<T>(T input)
    {
        return (await GetRequiredService<IValidator<T>>().ValidateAsync(input)).IsValid;
    }

    [Theory]
    [InlineData("cv.pdf", ResumeDocumentConstants.PdfContentType, true)]
    [InlineData("cv.docx", ResumeDocumentConstants.DocxContentType, true)]
    [InlineData("cv.pdf", ResumeDocumentConstants.GenericBinaryContentType, true)]
    [InlineData("cv.pdf", ResumeDocumentConstants.DocxContentType, false)]
    [InlineData("cv.txt", "text/plain", false)]
    [InlineData("cv.exe", ResumeDocumentConstants.GenericBinaryContentType, false)]
    public async Task Resume_uploads_accept_only_pdf_and_docx(string fileName, string contentType, bool expected)
    {
        var upload = new ResumeDocumentUploadDto { File = File(fileName, contentType, TestDocuments.Pdf) };

        (await IsValidAsync(upload)).ShouldBe(expected);
    }

    [Fact]
    public async Task Empty_and_oversized_uploads_are_rejected_before_reading()
    {
        var empty = new ResumeDocumentUploadDto { File = File("cv.pdf", ResumeDocumentConstants.PdfContentType, []) };
        var oversized = new ResumeDocumentUploadDto
        {
            File = File("cv.pdf", ResumeDocumentConstants.PdfContentType, new byte[ResumeDocumentConstants.MaxSizeInBytes + 1])
        };

        (await IsValidAsync(empty)).ShouldBeFalse();
        (await IsValidAsync(oversized)).ShouldBeFalse();
    }

    [Fact]
    public async Task Chat_requests_are_limited_in_size_and_temperature()
    {
        var tooLong = new string('x', AiTaskConstants.MessageContentMaxLength);
        var tooMuchInTotal = Enumerable.Repeat(new AiChatMessageDto(AiChatRole.User, tooLong),
            AiTaskConstants.TotalContentMaxLength / AiTaskConstants.MessageContentMaxLength + 1).ToList();

        (await IsValidAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, "Merhaba")], 0.2))).ShouldBeTrue();
        (await IsValidAsync(new AiChatTaskCreateDto([], null))).ShouldBeFalse();
        (await IsValidAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, " ")], null))).ShouldBeFalse();
        (await IsValidAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, "x")], 1.5))).ShouldBeFalse();
        (await IsValidAsync(new AiChatTaskCreateDto([new AiChatMessageDto((AiChatRole)9, "x")], null))).ShouldBeFalse();
        (await IsValidAsync(new AiChatTaskCreateDto(tooMuchInTotal, null))).ShouldBeFalse();
    }

    [Fact]
    public async Task Parsed_resume_dates_and_confidence_are_checked()
    {
        var resume = FakeResumeParsingProvider.DefaultResume;
        var reversedDates = resume with
        {
            Experiences = [resume.Experiences[0] with { StartDate = "2022-05", EndDate = "2021-01", IsCurrent = false }]
        };
        var badMonth = resume with { Experiences = [resume.Experiences[0] with { StartDate = "2020-13" }] };
        var badConfidence = resume with { Skills = [resume.Skills[0] with { Confidence = 1.2 }] };

        (await IsValidAsync(resume)).ShouldBeTrue();
        (await IsValidAsync(reversedDates)).ShouldBeFalse();
        (await IsValidAsync(badMonth)).ShouldBeFalse();
        (await IsValidAsync(badConfidence)).ShouldBeFalse();
    }

    [Fact]
    public async Task Job_postings_need_a_valid_experience_range_and_source_url()
    {
        var job = new JobSaveDto(".NET Developer", "Acme", "ABP, PostgreSQL", ["C#"], null, null, 2, 5, "İstanbul",
            JobWorkMode.Hybrid, EmploymentType.FullTime, null, "https://jobs.example.test/1");

        (await IsValidAsync(job)).ShouldBeTrue();
        (await IsValidAsync(job with { MinimumExperienceYears = 6 })).ShouldBeFalse();
        (await IsValidAsync(job with { SourceUrl = "javascript:alert(1)" })).ShouldBeFalse();
        (await IsValidAsync(job with { Title = " " })).ShouldBeFalse();
    }

    [Fact]
    public async Task Page_sizes_are_capped()
    {
        (await IsValidAsync(new AiTaskListInput { MaxResultCount = PagingConstants.MaxPageSize })).ShouldBeTrue();
        (await IsValidAsync(new AiTaskListInput { MaxResultCount = PagingConstants.MaxPageSize + 1 })).ShouldBeFalse();
        (await IsValidAsync(new AiTaskListInput { SkipCount = -1 })).ShouldBeFalse();
    }

    [Fact]
    public async Task Job_match_inputs_reject_empty_ids_and_oversized_pages()
    {
        (await IsValidAsync(new JobMatchCreateDto(null))).ShouldBeTrue();
        (await IsValidAsync(new JobMatchCreateDto(Guid.NewGuid()))).ShouldBeTrue();
        (await IsValidAsync(new JobMatchCreateDto(Guid.Empty))).ShouldBeFalse();

        (await IsValidAsync(new JobMatchListInput { JobId = Guid.NewGuid() })).ShouldBeTrue();
        (await IsValidAsync(new JobMatchListInput { JobId = Guid.Empty })).ShouldBeFalse();
        (await IsValidAsync(new JobMatchListInput { ResumeDocumentId = Guid.Empty })).ShouldBeFalse();
        (await IsValidAsync(new JobMatchListInput { MaxResultCount = PagingConstants.MaxPageSize + 1 })).ShouldBeFalse();
    }
}
