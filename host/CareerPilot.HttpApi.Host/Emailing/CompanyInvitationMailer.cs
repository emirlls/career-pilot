using System;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Companies;
using CareerPilot.Localization;
using Microsoft.Extensions.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Emailing;
using Volo.Abp.TextTemplating;
using Volo.Abp.Timing;
using Volo.Abp.UI.Navigation.Urls;

namespace CareerPilot.Emailing;

/// <summary>
/// Mails a company invitation with the CareerPilot template: who invites, for which role, the accept button (the web
/// client's join page reads the token) and how long the link lasts. Invitations count against the site's daily quota.
/// </summary>
public class CompanyInvitationMailer : ICompanyInvitationMailer, ITransientDependency
{
    /// <summary>AppUrlOptions entry of the web client's page that accepts an invitation.</summary>
    public const string AcceptUrlName = "CareerPilot.CompanyInvitation";

    private const string AppName = "CareerPilot";
    private const string MailKind = "company-invitation";

    private readonly IEmailSender _emailSender;
    private readonly ITemplateRenderer _templateRenderer;
    private readonly IAppUrlProvider _appUrlProvider;
    private readonly IStringLocalizer<CareerPilotResource> _localizer;
    private readonly MailSendLimiter _mailSendLimiter;
    private readonly IClock _clock;

    public CompanyInvitationMailer(
        IEmailSender emailSender,
        ITemplateRenderer templateRenderer,
        IAppUrlProvider appUrlProvider,
        IStringLocalizer<CareerPilotResource> localizer,
        MailSendLimiter mailSendLimiter,
        IClock clock
    )
    {
        _emailSender = emailSender;
        _templateRenderer = templateRenderer;
        _appUrlProvider = appUrlProvider;
        _localizer = localizer;
        _mailSendLimiter = mailSendLimiter;
        _clock = clock;
    }

    public async Task<bool> SendAsync(CompanyInvitationMail mail, CancellationToken cancellationToken = default)
    {
        if (!_mailSendLimiter.TryAcquireSiteQuota(MailKind))
        {
            return false;
        }

        var url = await _appUrlProvider.GetUrlAsync(AppName, AcceptUrlName);
        var role = _localizer[$"Email:CompanyInvitation:Role:{mail.Role}"].Value;
        var body = await _templateRenderer.RenderAsync(CareerPilotEmailTemplates.CompanyInvitation, new
        {
            link = $"{url}?token={UrlEncoder.Default.Encode(mail.Token)}",
            invitation_text = string.IsNullOrWhiteSpace(mail.CompanyName)
                ? _localizer["Email:CompanyInvitation:BodyWithoutName", role].Value
                : _localizer["Email:CompanyInvitation:Body", mail.CompanyName, role].Value,
            valid_hours = Math.Max(1, (int)Math.Round((mail.ExpiresAt - _clock.Now).TotalHours))
        });

        await _emailSender.SendAsync(mail.Email, _localizer["Email:CompanyInvitation:Subject"], body);
        return true;
    }
}
