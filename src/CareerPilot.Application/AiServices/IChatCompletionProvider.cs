using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;

namespace CareerPilot.AiServices;

public interface IChatCompletionProvider
{
    Task<ChatCompletionResult> CompleteAsync(ChatCompletionRequest request, CancellationToken cancellationToken = default);
}
