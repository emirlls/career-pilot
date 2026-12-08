using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;

namespace CareerPilot.AiServices;

public interface IJobRequirementExtractionProvider
{
    Task<JobRequirementExtractionResult> ExtractAsync(JobRequirementExtractionRequest request, CancellationToken cancellationToken = default);
}
