using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.Candidates;

public class CandidatePermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            CandidatePermissions.GroupName,
            CandidatePermissions.Default,
            CandidatePermissions.Manage,
            CandidatePermissions.Delete,
            CandidatePermissions.Note,
            CandidatePermissions.Search,
            CandidatePermissions.ManagePipeline,
            CandidatePermissions.Evaluate,
            CandidatePermissions.ViewAudit
        );
    }
}
