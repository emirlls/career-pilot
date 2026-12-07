namespace CareerPilot.AI;

public interface IAiTaskProcessor
{
    Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default);
}
