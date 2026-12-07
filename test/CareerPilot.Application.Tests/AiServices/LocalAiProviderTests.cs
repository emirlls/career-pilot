using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Shouldly;
using Xunit;

namespace CareerPilot.AiServices;

public class LocalAiProviderTests
{
    private static readonly ChatCompletionRequest ChatRequest = new([new ChatCompletionMessage(AiChatRole.User, "Merhaba")], 0.2);

    private static HttpClient Client(Func<HttpRequestMessage, HttpResponseMessage> respond)
    {
        return new HttpClient(new StubHandler(respond)) { BaseAddress = new Uri("http://localhost:8000/") };
    }

    private static HttpResponseMessage Json(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new HttpResponseMessage(statusCode) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }

    [Fact]
    public async Task A_chat_answer_is_returned_and_the_request_uses_the_contract()
    {
        string? body = null;
        var provider = new LocalAiChatCompletionProvider(Client(request =>
        {
            request.RequestUri!.AbsolutePath.ShouldBe("/" + LocalAiServiceConstants.ChatPath);
            body = request.Content!.ReadAsStringAsync().Result;
            return Json("{\"model\":\"qwen3:4b\",\"content\":\"Selam\"}");
        }));

        var result = await provider.CompleteAsync(ChatRequest);

        result.Succeeded.ShouldBeTrue();
        result.ModelName.ShouldBe("qwen3:4b");
        result.Content.ShouldBe("Selam");
        body.ShouldBe("{\"messages\":[{\"role\":\"user\",\"content\":\"Merhaba\"}],\"temperature\":0.2}");
    }

    [Theory]
    [InlineData("{\"model\":\"qwen3:4b\",\"content\":\"\"}")]
    [InlineData("{\"content\":\"x\"}")]
    [InlineData("not json")]
    [InlineData("null")]
    public async Task Unusable_chat_answers_are_invalid_responses(string json)
    {
        var result = await new LocalAiChatCompletionProvider(Client(_ => Json(json))).CompleteAsync(ChatRequest);

        result.Failure.ShouldBe(LocalAiResponseClassifier.InvalidResponse);
    }

    [Fact]
    public async Task Network_errors_and_timeouts_are_transient()
    {
        var unreachable = new LocalAiChatCompletionProvider(Client(_ => throw new HttpRequestException("refused")));
        var slow = new LocalAiChatCompletionProvider(Client(_ => throw new TaskCanceledException("timeout")));
        var busy = new LocalAiChatCompletionProvider(Client(_ => Json("{}", HttpStatusCode.ServiceUnavailable)));

        (await unreachable.CompleteAsync(ChatRequest)).Failure.ShouldBe(LocalAiResponseClassifier.Unavailable);
        (await slow.CompleteAsync(ChatRequest)).Failure.ShouldBe(LocalAiResponseClassifier.Timeout);
        (await busy.CompleteAsync(ChatRequest)).Failure!.IsTransient.ShouldBeTrue();
    }

    [Fact]
    public async Task A_parsed_resume_is_read_from_the_camel_case_contract()
    {
        var provider = new LocalAiResumeParsingProvider(Client(request =>
        {
            request.RequestUri!.AbsolutePath.ShouldBe("/" + LocalAiServiceConstants.ResumeParsePath);
            request.Content.ShouldBeOfType<MultipartFormDataContent>();
            return Json("""
                {"model":"qwen3:4b","promptVersion":"resume-parse-v2","extractedText":"Ayşe Yılmaz",
                 "parsedResume":{"fullName":"Ayşe Yılmaz","headline":null,"summary":null,"location":null,
                   "experiences":[],"education":[],"skills":[{"name":"C#","category":"technical","evidence":"C#","confidence":0.9}],
                   "languages":[],"certifications":[]}}
                """);
        }));

        var result = await provider.ParseAsync("cv.pdf", ResumeDocumentConstants.PdfContentType, new MemoryStream(TestDocuments.Pdf));

        result.Succeeded.ShouldBeTrue();
        result.PromptVersion.ShouldBe("resume-parse-v2");
        result.ParsedResume!.FullName.ShouldBe("Ayşe Yılmaz");
        result.ParsedResume.Skills[0].Confidence.ShouldBe(0.9);
    }

    [Fact]
    public async Task An_unreadable_document_is_not_retried()
    {
        var provider = new LocalAiResumeParsingProvider(Client(_ => Json("{}", HttpStatusCode.UnprocessableEntity)));

        var result = await provider.ParseAsync("cv.pdf", ResumeDocumentConstants.PdfContentType, new MemoryStream(TestDocuments.Pdf));

        result.Failure!.Code.ShouldBe(ExceptionCodes.LocalAiService.UnprocessableDocument);
        result.Failure.IsTransient.ShouldBeFalse();
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(respond(request));
        }
    }
}
