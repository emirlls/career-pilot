using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Shouldly;
using Xunit;

namespace CareerPilot.AiServices;

public class LocalAiCareerProvidersTests
{
    private static readonly CareerAssistantRequest AssistantRequest = new(
        "Kubernetes deneyimim nedir?",
        [new ChatCompletionMessage(AiChatRole.User, "Merhaba")],
        [new CareerAssistantSource("S1", "Mülakat", "Kubernetes soruldu."), new CareerAssistantSource("S2", "Plan", "Sertifika al.")]);

    private static readonly InterviewQuestionsRequest QuestionsRequest = new("Backend Developer", null, ["C#"], 3, "tr");

    private static readonly InterviewFeedbackRequest FeedbackRequest = new("Backend Developer", "Neden biz?", "Çünkü...", null, "en");

    private static HttpClient Client(Func<HttpRequestMessage, HttpResponseMessage> respond) =>
        new(new StubHandler(respond)) { BaseAddress = new Uri("http://localhost:8000/") };

    private static HttpResponseMessage Json(object body, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var json = body as string ?? JsonSerializer.Serialize(body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        return new HttpResponseMessage(statusCode) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }

    [Fact]
    public async Task The_assistant_request_uses_the_contract_and_unknown_citations_are_dropped()
    {
        string? body = null;
        var provider = new LocalAiCareerAssistantProvider(Client(request =>
        {
            request.RequestUri!.AbsolutePath.ShouldBe("/" + LocalAiServiceConstants.AssistantAnswerPath);
            body = request.Content!.ReadAsStringAsync().Result;
            return Json(new { model = "qwen3:4b", promptVersion = "v1", answer = " Evet [S1] ", citations = new[] { "S1", "S7", "S1" }, grounded = true });
        }));

        var result = await provider.AnswerAsync(AssistantRequest);

        result.Succeeded.ShouldBeTrue();
        result.Answer.ShouldBe("Evet [S1]");
        result.Citations.ShouldBe(["S1"]);
        result.Grounded.ShouldBeTrue();
        body.ShouldNotBeNull().ShouldContain("\"question\":\"Kubernetes deneyimim nedir?\"");
        body.ShouldContain("\"role\":\"user\"");
        body.ShouldContain("{\"id\":\"S1\",\"title\":\"Mülakat\",\"text\":\"Kubernetes soruldu.\"}");
    }

    [Fact]
    public async Task An_answer_citing_nothing_it_was_given_is_not_grounded()
    {
        var provider = new LocalAiCareerAssistantProvider(Client(_ =>
            Json(new { model = "m", promptVersion = "v1", answer = "Bilmiyorum", citations = new[] { "S9" }, grounded = true })));

        var result = await provider.AnswerAsync(AssistantRequest);

        result.Grounded.ShouldBeFalse();
        result.Citations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"model\":\"\",\"answer\":\"x\",\"citations\":[]}")]
    [InlineData("{\"model\":\"m\",\"answer\":\" \",\"citations\":[]}")]
    [InlineData("{\"model\":\"m\",\"answer\":\"x\"}")]
    public async Task Unusable_assistant_answers_are_invalid_responses(string json)
    {
        var result = await new LocalAiCareerAssistantProvider(Client(_ => Json(json))).AnswerAsync(AssistantRequest);

        result.Failure.ShouldBe(LocalAiResponseClassifier.InvalidResponse);
    }

    [Fact]
    public async Task Questions_are_read_with_their_categories()
    {
        string? body = null;
        var provider = new LocalAiInterviewCoachProvider(Client(request =>
        {
            request.RequestUri!.AbsolutePath.ShouldBe("/" + LocalAiServiceConstants.InterviewQuestionsPath);
            body = request.Content!.ReadAsStringAsync().Result;
            return Json(new
            {
                model = "qwen3:4b", promptVersion = "v1",
                questions = new[] { new { text = " Kendinizden bahseder misiniz? ", category = "behavioral" }, new { text = "Rolün zorluğu?", category = "roleSpecific" } }
            });
        }));

        var result = await provider.GenerateQuestionsAsync(QuestionsRequest);

        result.Succeeded.ShouldBeTrue();
        result.Questions!.Count.ShouldBe(2);
        result.Questions[0].Text.ShouldBe("Kendinizden bahseder misiniz?");
        result.Questions[1].Category.ShouldBe(InterviewQuestionCategory.RoleSpecific);
        body.ShouldBe("{\"targetRole\":\"Backend Developer\",\"jobDescription\":null,\"requirements\":[\"C#\"],\"questionCount\":3,\"language\":\"tr\"}");
    }

    [Theory]
    [InlineData("{\"model\":\"m\",\"questions\":[]}")]
    [InlineData("{\"model\":\"m\",\"questions\":[{\"text\":\"x\",\"category\":\"unknown\"}]}")]
    [InlineData("{\"model\":\"m\",\"questions\":[{\"text\":\" \",\"category\":\"technical\"}]}")]
    [InlineData("{\"model\":\"m\",\"questions\":[{\"text\":\"x\"}]}")]
    public async Task Unusable_question_sets_are_invalid_responses(string json)
    {
        var result = await new LocalAiInterviewCoachProvider(Client(_ => Json(json))).GenerateQuestionsAsync(QuestionsRequest);

        result.Failure.ShouldBe(LocalAiResponseClassifier.InvalidResponse);
    }

    [Fact]
    public async Task Feedback_is_read_and_trimmed()
    {
        var provider = new LocalAiInterviewCoachProvider(Client(request =>
        {
            request.RequestUri!.AbsolutePath.ShouldBe("/" + LocalAiServiceConstants.InterviewFeedbackPath);
            return Json(new
            {
                model = "qwen3:4b", promptVersion = "v1",
                feedback = new { summary = " İyi ", strengths = new[] { "Net" }, improvements = new[] { "Örnek ver" }, suggestedStructure = " " }
            });
        }));

        var result = await provider.GiveFeedbackAsync(FeedbackRequest);

        result.Succeeded.ShouldBeTrue();
        result.Feedback!.Summary.ShouldBe("İyi");
        result.Feedback.Strengths.ShouldBe(["Net"]);
        result.Feedback.SuggestedStructure.ShouldBeNull();
    }

    [Theory]
    [InlineData("{\"model\":\"m\"}")]
    [InlineData("{\"model\":\"m\",\"feedback\":{\"summary\":\" \"}}")]
    [InlineData("{\"model\":\"m\",\"feedback\":{\"summary\":\"x\",\"strengths\":[\"a\",\"b\",\"c\",\"d\",\"e\",\"f\"]}}")]
    [InlineData("{\"model\":\"m\",\"feedback\":{\"summary\":\"x\",\"improvements\":[\" \"]}}")]
    public async Task Unusable_feedback_is_an_invalid_response(string json)
    {
        var result = await new LocalAiInterviewCoachProvider(Client(_ => Json(json))).GiveFeedbackAsync(FeedbackRequest);

        result.Failure.ShouldBe(LocalAiResponseClassifier.InvalidResponse);
    }

    [Fact]
    public async Task Network_errors_and_timeouts_are_transient()
    {
        (await new LocalAiCareerAssistantProvider(Client(_ => throw new HttpRequestException("refused"))).AnswerAsync(AssistantRequest))
            .Failure.ShouldBe(LocalAiResponseClassifier.Unavailable);
        (await new LocalAiInterviewCoachProvider(Client(_ => throw new TaskCanceledException("timeout"))).GenerateQuestionsAsync(QuestionsRequest))
            .Failure.ShouldBe(LocalAiResponseClassifier.Timeout);
        (await new LocalAiInterviewCoachProvider(Client(_ => Json("{}", HttpStatusCode.ServiceUnavailable))).GiveFeedbackAsync(FeedbackRequest))
            .Failure!.IsTransient.ShouldBeTrue();
        (await new LocalAiCareerAssistantProvider(Client(_ => Json("{}", HttpStatusCode.UnprocessableEntity))).AnswerAsync(AssistantRequest))
            .Failure!.IsTransient.ShouldBeFalse();
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(respond(request));
        }
    }
}
