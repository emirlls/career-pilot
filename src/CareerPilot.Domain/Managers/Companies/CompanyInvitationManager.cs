using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Models.Companies;
using CareerPilot.Repositories.Companies;
using CareerPilot.Security;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Companies;

public class CompanyInvitationManager : DomainService
{
    private readonly ICompanyInvitationRepository _companyInvitationRepository;
    private readonly ICompanyInvitationTokenGenerator _companyInvitationTokenGenerator;

    public CompanyInvitationManager(
        ICompanyInvitationRepository companyInvitationRepository,
        ICompanyInvitationTokenGenerator companyInvitationTokenGenerator
    )
    {
        _companyInvitationRepository = companyInvitationRepository;
        _companyInvitationTokenGenerator = companyInvitationTokenGenerator;
    }

    public async Task<CreatedCompanyInvitation> CreateAsync(
        Guid tenantId,
        string email,
        CompanyRole role,
        int validityHours,
        CancellationToken cancellationToken = default
    )
    {
        if (validityHours is < CompanyInvitationConstants.MinValidityHours or > CompanyInvitationConstants.MaxValidityHours)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.InvalidExpiry);
        }

        var now = Clock.Now;
        var token = _companyInvitationTokenGenerator.Generate();
        var invitation = new CompanyInvitation(
            GuidGenerator.Create(), tenantId, email, token.Hash, role, now.AddHours(validityHours), now);

        await _companyInvitationRepository.InsertAsync(invitation, autoSave: true, cancellationToken);
        return new CreatedCompanyInvitation(invitation, token.Value);
    }

    public async Task<CompanyInvitation> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var tokenHash = _companyInvitationTokenGenerator.Hash(token);
        var invitation = await _companyInvitationRepository.FindByTokenHashAcrossTenantsAsync(tokenHash, cancellationToken);
        return invitation?.TenantId is null
            ? throw new BusinessException(ExceptionCodes.CompanyInvitation.NotFound)
            : invitation;
    }
}
