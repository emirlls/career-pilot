using CareerPilot.Entities.Profiles;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Profiles;

public interface IIndividualProfileRepository : IRepository<IndividualProfile, Guid>
{
    Task<IndividualProfile?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
