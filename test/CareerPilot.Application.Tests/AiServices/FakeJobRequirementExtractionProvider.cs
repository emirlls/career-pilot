using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.AiServices;

/// <summary>Answers with queued results, or with <see cref="DefaultRequirements"/> when nothing is queued.</summary>
public class FakeJobRequirementExtractionProvider : IJobRequirementExtractionProvider, ISingletonDependency
{
    public const string ModelName = "fake-model";

    public static readonly JobRequirementsDto DefaultRequirements = new(
        ["C#", "PostgreSQL"], ["Docker"], ["İngilizce B2"], 3, null, JobWorkMode.Remote, EmploymentType.FullTime, null);

    private readonly ConcurrentQueue<JobRequirementExtractionResult> _results = new();

    public JobRequirementExtractionRequest? LastRequest { get; private set; }

    public void Enqueue(JobRequirementExtractionResult result) => _results.Enqueue(result);

    public Task<JobRequirementExtractionResult> ExtractAsync(
        JobRequirementExtractionRequest request,
        CancellationToken cancellationToken = default
    )
    {
        LastRequest = request;
        return Task.FromResult(_results.TryDequeue(out var result)
            ? result
            : JobRequirementExtractionResult.Success(ModelName, DefaultRequirements));
    }
}
