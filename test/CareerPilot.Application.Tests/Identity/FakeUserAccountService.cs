using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Identity;

/// <summary>Records (de)activations; the test database has no identity tables.</summary>
public class FakeUserAccountService : IUserAccountService, ISingletonDependency
{
    public ConcurrentDictionary<Guid, bool> Deactivated { get; } = new();

    public Task DeactivateAsync(Guid userId, bool removePersonalDetails, CancellationToken cancellationToken = default)
    {
        Deactivated[userId] = removePersonalDetails;
        return Task.CompletedTask;
    }

    public Task ActivateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        Deactivated.TryRemove(userId, out _);
        return Task.CompletedTask;
    }
}
