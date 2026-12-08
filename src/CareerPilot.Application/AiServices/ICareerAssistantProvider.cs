using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;

namespace CareerPilot.AiServices;

public interface ICareerAssistantProvider
{
    Task<CareerAssistantResult> AnswerAsync(CareerAssistantRequest request, CancellationToken cancellationToken = default);
}
