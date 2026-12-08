using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.AiServices;

/// <summary>Answers with queued results, or echoes the last message when nothing is queued.</summary>
public class FakeChatCompletionProvider : IChatCompletionProvider, ISingletonDependency
{
    public const string ModelName = "fake-model";

    private readonly ConcurrentQueue<ChatCompletionResult> _results = new();

    public ChatCompletionRequest? LastRequest { get; private set; }

    public void Enqueue(ChatCompletionResult result) => _results.Enqueue(result);

    public Task<ChatCompletionResult> CompleteAsync(ChatCompletionRequest request, CancellationToken cancellationToken = default)
    {
        LastRequest = request;
        return Task.FromResult(_results.TryDequeue(out var result)
            ? result
            : ChatCompletionResult.Success(ModelName, "Yanıt: " + request.Messages[^1].Content));
    }
}
