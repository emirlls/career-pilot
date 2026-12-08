using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Companies;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Companies;

public interface ICompanyMembershipAppService : IApplicationService
{
    /// <summary>The companies the current user is an active member of.</summary>
    Task<List<CompanyMembershipDto>> GetMineAsync(CancellationToken cancellationToken = default);
}
