using CareerPilot.Dtos.Companies;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Companies;

public interface ICompanyMembershipAppService : IApplicationService
{
    Task<IReadOnlyList<CompanyMembershipDto>> GetMineAsync(CancellationToken cancellationToken = default);
}

