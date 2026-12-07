using CareerPilot.Constants;
using CareerPilot.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace CareerPilot.Permissions;

public sealed class CareerPilotPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(CareerPilotPermissions.GroupName, L(LocalizationKeys.Permissions.CareerPilot));
        var profiles = group.AddPermission(
            CareerPilotPermissions.Profiles.GroupName,
            L(LocalizationKeys.Permissions.Profiles));
        profiles.AddChild(CareerPilotPermissions.Profiles.Read, L(LocalizationKeys.Permissions.ProfilesRead));
        profiles.AddChild(CareerPilotPermissions.Profiles.Update, L(LocalizationKeys.Permissions.ProfilesUpdate));

        var memberships = group.AddPermission(
            CareerPilotPermissions.Memberships.GroupName,
            L(LocalizationKeys.Permissions.Memberships));
        memberships.AddChild(CareerPilotPermissions.Memberships.Read, L(LocalizationKeys.Permissions.MembershipsRead));
        memberships.AddChild(CareerPilotPermissions.Memberships.Invite, L(LocalizationKeys.Permissions.MembershipsInvite));
        memberships.AddChild(CareerPilotPermissions.Memberships.Manage, L(LocalizationKeys.Permissions.MembershipsManage));
        group.AddPermission(CareerPilotPermissions.Companies.Provision, L(LocalizationKeys.Permissions.CompaniesProvision));

        var aiTasks = group.AddPermission(
            CareerPilotPermissions.AiTasks.GroupName,
            L(LocalizationKeys.Permissions.AiTasks));
        aiTasks.AddChild(CareerPilotPermissions.AiTasks.Read, L(LocalizationKeys.Permissions.AiTasksRead));
        aiTasks.AddChild(CareerPilotPermissions.AiTasks.Submit, L(LocalizationKeys.Permissions.AiTasksSubmit));

        var resumeDocuments = group.AddPermission(
            CareerPilotPermissions.ResumeDocuments.GroupName,
            L(LocalizationKeys.Permissions.ResumeDocuments));
        resumeDocuments.AddChild(CareerPilotPermissions.ResumeDocuments.Read, L(LocalizationKeys.Permissions.ResumeDocumentsRead));
        resumeDocuments.AddChild(CareerPilotPermissions.ResumeDocuments.Upload, L(LocalizationKeys.Permissions.ResumeDocumentsUpload));
        resumeDocuments.AddChild(CareerPilotPermissions.ResumeDocuments.Delete, L(LocalizationKeys.Permissions.ResumeDocumentsDelete));
        resumeDocuments.AddChild(CareerPilotPermissions.ResumeDocuments.Parse, L(LocalizationKeys.Permissions.ResumeDocumentsParse));

        var jobs = group.AddPermission(CareerPilotPermissions.Jobs.GroupName, L(LocalizationKeys.Permissions.Jobs));
        jobs.AddChild(CareerPilotPermissions.Jobs.Read, L(LocalizationKeys.Permissions.JobsRead));
        jobs.AddChild(CareerPilotPermissions.Jobs.ManagePersonal, L(LocalizationKeys.Permissions.JobsManagePersonal));
        jobs.AddChild(CareerPilotPermissions.Jobs.ManageCompany, L(LocalizationKeys.Permissions.JobsManageCompany));
        jobs.AddChild(CareerPilotPermissions.Jobs.PublishCompany, L(LocalizationKeys.Permissions.JobsPublishCompany));

        var applications = group.AddPermission(
            CareerPilotPermissions.Applications.GroupName, L(LocalizationKeys.Permissions.Applications));
        applications.AddChild(CareerPilotPermissions.Applications.Read, L(LocalizationKeys.Permissions.ApplicationsRead));
        applications.AddChild(CareerPilotPermissions.Applications.Manage, L(LocalizationKeys.Permissions.ApplicationsManage));
    }

    private static LocalizableString L(string name) => LocalizableString.Create<CareerPilotResource>(name);
}
