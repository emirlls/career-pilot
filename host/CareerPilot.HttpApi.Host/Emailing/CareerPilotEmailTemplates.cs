using CareerPilot.Localization;
using Volo.Abp.TextTemplating;
using Volo.Abp.TextTemplating.VirtualFiles;

namespace CareerPilot.Emailing;

public static class CareerPilotEmailTemplates
{
    public const string Layout = "CareerPilot.Email.Layout";
    public const string PasswordReset = "CareerPilot.Email.PasswordReset";
    public const string EmailConfirmation = "CareerPilot.Email.EmailConfirmation";
    public const string CompanyInvitation = "CareerPilot.Email.CompanyInvitation";
}

/// <summary>
/// Branded HTML mails. One template file per mail; the texts come from the CareerPilot localization resource
/// (Email:* keys), so the mail is written in the language of the request.
/// </summary>
public class CareerPilotEmailTemplateDefinitionProvider : TemplateDefinitionProvider
{
    public override void Define(ITemplateDefinitionContext context)
    {
        context.Add(
            new TemplateDefinition(CareerPilotEmailTemplates.Layout, localizationResource: typeof(CareerPilotResource), isLayout: true)
                .WithVirtualFilePath("/Emailing/Templates/Layout.tpl", isInlineLocalized: true),
            new TemplateDefinition(CareerPilotEmailTemplates.PasswordReset, localizationResource: typeof(CareerPilotResource), layout: CareerPilotEmailTemplates.Layout)
                .WithVirtualFilePath("/Emailing/Templates/PasswordReset.tpl", isInlineLocalized: true),
            new TemplateDefinition(CareerPilotEmailTemplates.EmailConfirmation, localizationResource: typeof(CareerPilotResource), layout: CareerPilotEmailTemplates.Layout)
                .WithVirtualFilePath("/Emailing/Templates/EmailConfirmation.tpl", isInlineLocalized: true),
            new TemplateDefinition(CareerPilotEmailTemplates.CompanyInvitation, localizationResource: typeof(CareerPilotResource), layout: CareerPilotEmailTemplates.Layout)
                .WithVirtualFilePath("/Emailing/Templates/CompanyInvitation.tpl", isInlineLocalized: true)
        );
    }
}
