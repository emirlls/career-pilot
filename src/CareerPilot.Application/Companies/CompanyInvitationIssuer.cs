using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Companies;
using CareerPilot.Enums;
using CareerPilot.Managers.Companies;
using CareerPilot.Profiles.Companies;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Companies;

/// <summary>
/// Creates a company invitation and mails its link to the invited address. A mail that cannot be sent does not undo
/// the invitation: the answer says so, and the inviter can still pass the link on.
/// </summary>
public class CompanyInvitationIssuer : ITransientDependency
{
    private readonly CompanyInvitationManager _companyInvitationManager;
    private readonly ICompanyInvitationMailer _companyInvitationMailer;
    private readonly CompanyMapper _companyMapper;

    public ILogger<CompanyInvitationIssuer> Logger { get; set; } = NullLogger<CompanyInvitationIssuer>.Instance;

    public CompanyInvitationIssuer(
        CompanyInvitationManager companyInvitationManager,
        ICompanyInvitationMailer companyInvitationMailer,
        CompanyMapper companyMapper
    )
    {
        _companyInvitationManager = companyInvitationManager;
        _companyInvitationMailer = companyInvitationMailer;
        _companyMapper = companyMapper;
    }

    /// <param name="companyName">The company's name for the mail; <c>null</c> when it is not known.</param>
    /// <param name="validityHours"><c>null</c> for <see cref="CompanyInvitationConstants.DefaultValidityHours"/>.</param>
    public async Task<CompanyInvitationDto> IssueAsync(
        Guid tenantId,
        string? companyName,
        string email,
        CompanyRole role,
        int? validityHours,
        CancellationToken cancellationToken = default
    )
    {
        var created = await _companyInvitationManager.CreateAsync(
            tenantId, email, role, validityHours ?? CompanyInvitationConstants.DefaultValidityHours, cancellationToken);
        var invitation = created.Invitation;

        // The invitation keeps the address normalized for comparison; the mail goes to it as it was written.
        var emailSent = await TrySendAsync(
            new CompanyInvitationMail(email.Trim(), companyName, role, created.Token, invitation.ExpiresAt), invitation.Id, cancellationToken);

        return _companyMapper.ToDto(invitation, created.Token, emailSent);
    }

    private async Task<bool> TrySendAsync(CompanyInvitationMail mail, Guid invitationId, CancellationToken cancellationToken)
    {
        try
        {
            return await _companyInvitationMailer.SendAsync(mail, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Logger.LogWarning(exception, "The mail of company invitation {InvitationId} could not be sent.", invitationId);
            return false;
        }
    }
}
