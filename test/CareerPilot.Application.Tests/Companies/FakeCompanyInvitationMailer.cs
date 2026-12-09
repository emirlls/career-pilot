using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Companies;

/// <summary>Records the invitation mails instead of sending them; can refuse or fail like the real mailer.</summary>
public class FakeCompanyInvitationMailer : ICompanyInvitationMailer, ISingletonDependency
{
    public ConcurrentQueue<CompanyInvitationMail> Sent { get; } = new();

    /// <summary><c>false</c> stands for a mail the site's daily mail quota refused.</summary>
    public bool Accepts { get; set; } = true;

    public Exception? Failure { get; set; }

    public Task<bool> SendAsync(CompanyInvitationMail mail, CancellationToken cancellationToken = default)
    {
        if (Failure is not null)
        {
            throw Failure;
        }

        if (Accepts)
        {
            Sent.Enqueue(mail);
        }

        return Task.FromResult(Accepts);
    }
}
