using System;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using CareerPilot.Emailing;
using CareerPilot.Localization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Volo.Abp.Account.Emailing;
using Volo.Abp.Account.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Emailing;
using Volo.Abp.Identity;
using Volo.Abp.Identity.AspNetCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TextTemplating;
using Volo.Abp.UI.Navigation.Urls;

namespace CareerPilot.Account;

/// <summary>
/// Sends the account mails with the CareerPilot templates (brand header, button, how long the link lasts):
/// the password reset, replacing ABP's plain one (same link, which the web client's reset page reads), and
/// the e-mail confirmation, which ABP's open-source module does not have.
/// </summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IAccountEmailer), typeof(AccountEmailer), typeof(CareerPilotAccountEmailer))]
public class CareerPilotAccountEmailer : AccountEmailer
{
    /// <summary>AppUrlOptions entry of the web client's confirmation page.</summary>
    public const string EmailConfirmationUrlName = "CareerPilot.EmailConfirmation";

    private const string AppName = "CareerPilot";

    private readonly IStringLocalizer<CareerPilotResource> _localizer;
    private readonly AbpPasswordResetTokenProviderOptions _resetTokenOptions;
    private readonly AbpEmailConfirmationTokenProviderOptions _confirmationTokenOptions;

    public CareerPilotAccountEmailer(
        IEmailSender emailSender,
        ITemplateRenderer templateRenderer,
        IStringLocalizer<AccountResource> stringLocalizer,
        IAppUrlProvider appUrlProvider,
        ICurrentTenant currentTenant,
        IStringLocalizer<CareerPilotResource> localizer,
        IOptions<AbpPasswordResetTokenProviderOptions> resetTokenOptions,
        IOptions<AbpEmailConfirmationTokenProviderOptions> confirmationTokenOptions
    ) : base(emailSender, templateRenderer, stringLocalizer, appUrlProvider, currentTenant)
    {
        _localizer = localizer;
        _resetTokenOptions = resetTokenOptions.Value;
        _confirmationTokenOptions = confirmationTokenOptions.Value;
    }

    /// <param name="returnUrl">A path of the web client, already checked to be local.</param>
    public virtual async Task SendEmailConfirmationLinkAsync(IdentityUser user, string token, string? returnUrl)
    {
        var url = await AppUrlProvider.GetUrlAsync(AppName, EmailConfirmationUrlName);
        var link = $"{url}?userId={user.Id}&token={UrlEncoder.Default.Encode(token)}";
        if (!string.IsNullOrEmpty(returnUrl))
        {
            link += "&returnUrl=" + UrlEncoder.Default.Encode(returnUrl);
        }

        var body = await TemplateRenderer.RenderAsync(CareerPilotEmailTemplates.EmailConfirmation, new
        {
            link,
            valid_hours = (int)Math.Round(_confirmationTokenOptions.TokenLifespan.TotalHours)
        });

        await EmailSender.SendAsync(user.Email, _localizer["Email:EmailConfirmation:Subject"], body);
    }

    public override async Task SendPasswordResetLinkAsync(
        IdentityUser user,
        string resetToken,
        string appName,
        string? returnUrl = null,
        string? returnUrlHash = null)
    {
        var url = await AppUrlProvider.GetResetPasswordUrlAsync(appName);
        var link = $"{url}?userId={user.Id}&{TenantResolverConsts.DefaultTenantKey}={user.TenantId}&resetToken={UrlEncoder.Default.Encode(resetToken)}";
        if (!string.IsNullOrEmpty(returnUrl))
        {
            link += "&returnUrl=" + NormalizeReturnUrl(returnUrl);
        }

        if (!string.IsNullOrEmpty(returnUrlHash))
        {
            link += "&returnUrlHash=" + returnUrlHash;
        }

        var body = await TemplateRenderer.RenderAsync(CareerPilotEmailTemplates.PasswordReset, new
        {
            link,
            valid_hours = (int)Math.Round(_resetTokenOptions.TokenLifespan.TotalHours)
        });

        await EmailSender.SendAsync(user.Email, _localizer["Email:PasswordReset:Subject"], body);
    }
}
