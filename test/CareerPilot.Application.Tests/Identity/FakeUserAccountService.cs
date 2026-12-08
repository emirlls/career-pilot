using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Identity;

/// <summary>Records deactivations; the test database has no identity tables.</summary>
public class FakeUserAccountService : IUserAccountService, ISingletonDependency
{
    public ConcurrentDictionary<Guid, bool> Deactivated { get; } = new();

    public Task DeactivateAsync(Guid userId, bool removePersonalDetails, CancellationToken cancellationToken = default)
    {
        Deactivated[userId] = removePersonalDetails;
        return Task.CompletedTask;
    }
}
