using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;

namespace CareerPilot.AiServices;

public interface IInterviewCoachProvider
{
    Task<InterviewQuestionsResult> GenerateQuestionsAsync(InterviewQuestionsRequest request, CancellationToken cancellationToken = default);

    Task<InterviewFeedbackResult> GiveFeedbackAsync(InterviewFeedbackRequest request, CancellationToken cancellationToken = default);
}
