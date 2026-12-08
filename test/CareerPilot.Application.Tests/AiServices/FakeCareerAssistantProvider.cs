using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.AiServices;

/// <summary>
/// Answers with queued results, or by citing every given source (and saying so when there are none). Like the real
/// provider, only ids of the sources that were sent survive.
/// </summary>
public class FakeCareerAssistantProvider : ICareerAssistantProvider, ISingletonDependency
{
    public const string ModelName = "fake-assistant";
    public const string NoSourcesAnswer = "Kaynaklarınızda bu bilgi yok.";

    private readonly ConcurrentQueue<Func<CareerAssistantRequest, CareerAssistantResult>> _answers = new();

    public CareerAssistantRequest? LastRequest { get; private set; }

    public int CallCount { get; private set; }

    public void Enqueue(CareerAssistantResult result) => _answers.Enqueue(_ => result);

    public void Enqueue(Func<CareerAssistantRequest, CareerAssistantResult> answer) => _answers.Enqueue(answer);

    public Task<CareerAssistantResult> AnswerAsync(CareerAssistantRequest request, CancellationToken cancellationToken = default)
    {
        CallCount++;
        LastRequest = request;
        if (_answers.TryDequeue(out var answer))
        {
            return Task.FromResult(answer(request));
        }

        if (request.Sources.Count == 0)
        {
            return Task.FromResult(CareerAssistantResult.Success(ModelName, NoSourcesAnswer, [], false));
        }

        var ids = request.Sources.Select(s => s.Id).ToList();
        var text = "Kaynaklarınıza göre: " + string.Join(" ", ids.Select(id => $"[{id}]"));
        return Task.FromResult(CareerAssistantResult.Success(ModelName, text, ids, true));
    }
}
