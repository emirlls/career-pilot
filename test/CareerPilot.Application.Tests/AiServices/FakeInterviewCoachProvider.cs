using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Enums;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.AiServices;

/// <summary>
/// Answers with queued results; by default one question more than requested (the practice keeps the requested
/// number) and feedback that quotes the answer.
/// </summary>
public class FakeInterviewCoachProvider : IInterviewCoachProvider, ISingletonDependency
{
    public const string ModelName = "fake-coach";

    private readonly ConcurrentQueue<InterviewQuestionsResult> _questions = new();
    private readonly ConcurrentQueue<InterviewFeedbackResult> _feedback = new();

    public InterviewQuestionsRequest? LastQuestionsRequest { get; private set; }

    public InterviewFeedbackRequest? LastFeedbackRequest { get; private set; }

    public void Enqueue(InterviewQuestionsResult result) => _questions.Enqueue(result);

    public void Enqueue(InterviewFeedbackResult result) => _feedback.Enqueue(result);

    public Task<InterviewQuestionsResult> GenerateQuestionsAsync(InterviewQuestionsRequest request, CancellationToken cancellationToken = default)
    {
        LastQuestionsRequest = request;
        if (_questions.TryDequeue(out var queued))
        {
            return Task.FromResult(queued);
        }

        var questions = Enumerable.Range(1, request.QuestionCount + 1)
            .Select(i => new GeneratedInterviewQuestion($"{request.TargetRole} soru {i}?", i % 2 == 0 ? InterviewQuestionCategory.Technical : InterviewQuestionCategory.Behavioral))
            .ToList();
        return Task.FromResult(InterviewQuestionsResult.Success(ModelName, questions));
    }

    public Task<InterviewFeedbackResult> GiveFeedbackAsync(InterviewFeedbackRequest request, CancellationToken cancellationToken = default)
    {
        LastFeedbackRequest = request;
        if (_feedback.TryDequeue(out var queued))
        {
            return Task.FromResult(queued);
        }

        return Task.FromResult(InterviewFeedbackResult.Success(ModelName, new InterviewFeedbackDto(
            "Yanıt: " + request.Answer, ["Somut örnek verdiniz."], ["Sonucu sayılarla anlatın."], "Durum, görev, eylem, sonuç")));
    }
}
