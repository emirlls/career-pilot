using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Consents;
using CareerPilot.Enums;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Consents;

public interface IUserConsentRepository : IRepository<UserConsent, Guid>
{
    Task<UserConsent?> FindByUserAsync(Guid userId, ConsentType type, CancellationToken cancellationToken = default);

    Task<List<UserConsent>> GetListByUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
