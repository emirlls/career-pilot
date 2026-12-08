using System;
using System.Collections.Generic;
using System.Linq;
using CareerPilot.Enums;
using CareerPilot.Permissions.AiTasks;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Permissions.Companies;
using CareerPilot.Permissions.CompanyMemberships;
using CareerPilot.Permissions.Documents;
using CareerPilot.Permissions.IndividualProfiles;
using CareerPilot.Permissions.JobApplications;
using CareerPilot.Permissions.CareerAssistant;
using CareerPilot.Permissions.CareerNotes;
using CareerPilot.Permissions.InterviewPractices;
using CareerPilot.Permissions.JobMatches;
using CareerPilot.Permissions.Jobs;
using CareerPilot.Permissions.MyAccount;
using CareerPilot.Permissions.Platform;
using Volo.Abp.Reflection;

namespace CareerPilot.Permissions;

/// <summary>
/// Platform-level permissions, one group per feature. Personal permissions go to every registered user through
/// the default individual role; company permissions are granted per tenant from the member's company role.
/// Who may act on a given record (owner, tenant) is still decided by the domain and repository rules.
/// </summary>
public static class CareerPilotPermissions
{
    public const string Prefix = "CareerPilot";

    private static readonly Type[] FeaturePermissionTypes =
    [
        typeof(IndividualProfilePermissions),
        typeof(CompanyMembershipPermissions),
        typeof(CompanyPermissions),
        typeof(AiTaskPermissions),
        typeof(ResumeDocumentPermissions),
        typeof(JobPermissions),
        typeof(JobApplicationPermissions),
        typeof(JobMatchPermissions),
        typeof(CareerNotePermissions),
        typeof(CareerAssistantPermissions),
        typeof(InterviewPracticePermissions),
        typeof(MyAccountPermissions),
        typeof(CandidatePermissions),
        typeof(PlatformPermissions)
    ];

    /// <summary>What every registered user needs for the personal career features.</summary>
    private static readonly string[] IndividualPermissions =
    [
        IndividualProfilePermissions.Default,
        IndividualProfilePermissions.Update,
        CompanyMembershipPermissions.Default,
        AiTaskPermissions.Default,
        AiTaskPermissions.Submit,
        ResumeDocumentPermissions.Default,
        ResumeDocumentPermissions.Upload,
        ResumeDocumentPermissions.Delete,
        ResumeDocumentPermissions.Parse,
        JobPermissions.Default,
        JobPermissions.ManagePersonal,
        JobApplicationPermissions.Default,
        JobApplicationPermissions.Manage,
        JobMatchPermissions.Default,
        JobMatchPermissions.Create,
        CareerNotePermissions.Default,
        CareerNotePermissions.Manage,
        CareerAssistantPermissions.Ask,
        InterviewPracticePermissions.Default,
        InterviewPracticePermissions.Manage,
        MyAccountPermissions.Default,
        MyAccountPermissions.Manage
    ];

    private static readonly string[] AllCandidatePermissions =
    [
        CandidatePermissions.Default,
        CandidatePermissions.Manage,
        CandidatePermissions.Delete,
        CandidatePermissions.Note,
        CandidatePermissions.Search,
        CandidatePermissions.ManagePipeline,
        CandidatePermissions.Evaluate,
        CandidatePermissions.ViewAudit
    ];

    public static IReadOnlyList<string> GetAll()
    {
        return FeaturePermissionTypes
            .SelectMany(ReflectionHelper.GetPublicConstantsRecursively)
            .Where(IsPermissionName)
            .ToList();
    }

    public static IReadOnlyList<string> GetIndividualPermissions()
    {
        return IndividualPermissions;
    }

    /// <summary>Permissions granted inside a company tenant for the member's role.</summary>
    public static IReadOnlyList<string> GetCompanyRolePermissions(CompanyRole role)
    {
        return role switch
        {
            CompanyRole.Owner =>
            [
                CompanyMembershipPermissions.Default, CompanyMembershipPermissions.Invite, CompanyMembershipPermissions.Manage,
                AiTaskPermissions.Default, AiTaskPermissions.Submit,
                JobPermissions.Default, JobPermissions.ManageCompany, JobPermissions.PublishCompany,
                .. AllCandidatePermissions
            ],
            CompanyRole.Recruiter =>
            [
                CompanyMembershipPermissions.Default,
                AiTaskPermissions.Default, AiTaskPermissions.Submit,
                JobPermissions.Default, JobPermissions.ManageCompany, JobPermissions.PublishCompany,
                .. AllCandidatePermissions
            ],
            CompanyRole.HiringManager =>
            [
                CompanyMembershipPermissions.Default,
                AiTaskPermissions.Default, AiTaskPermissions.Submit,
                JobPermissions.Default, JobPermissions.ManageCompany,
                CandidatePermissions.Default, CandidatePermissions.Note, CandidatePermissions.Search, CandidatePermissions.Evaluate
            ],
            CompanyRole.CompanyViewer => [CompanyMembershipPermissions.Default, JobPermissions.Default, CandidatePermissions.Default],
            _ => []
        };
    }

    /// <summary>Permission names are <c>CareerPilot.{Feature}.{Type}</c>; group names (<c>CareerPilot.{Feature}</c>) are skipped.</summary>
    private static bool IsPermissionName(string name) => name.Count(c => c == '.') == 2;
}
