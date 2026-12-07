namespace CareerPilot.AI;

public interface IResumeParseProcessor
{
    Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default);
}
