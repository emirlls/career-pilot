using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.IndividualProfiles;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.IndividualProfiles;

public interface IIndividualProfileRepository : IRepository<IndividualProfile, Guid>
{
    Task<IndividualProfile?> FindByUserIdAsync(Guid userId, bool includeDetails = false, CancellationToken cancellationToken = default);
}
