using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.InterviewPractices;

public class InterviewPracticePermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(context, InterviewPracticePermissions.GroupName, InterviewPracticePermissions.Default, InterviewPracticePermissions.Manage);
    }
}
