using System.Threading;
using System.Threading.Tasks;

namespace CareerPilot.Companies;

/// <summary>Mails the link of a new company invitation to the invited address. Implemented by the API host.</summary>
public interface ICompanyInvitationMailer
{
    /// <returns><c>false</c> when the mail was not sent because the site's mail limits refused it.</returns>
    Task<bool> SendAsync(CompanyInvitationMail mail, CancellationToken cancellationToken = default);
}
