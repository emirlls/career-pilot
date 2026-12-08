using CareerPilot.Constants;

namespace CareerPilot.Permissions.Documents;

public static class ResumeDocumentPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.ResumeDocuments";

    /// <summary>List, download and read the parse results of the own resumes.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Upload resumes (PDF or DOCX).</summary>
    public const string Upload = $"{GroupName}.{PermissionTypes.Upload}";

    /// <summary>Delete the own resumes with their parse results.</summary>
    public const string Delete = $"{GroupName}.{PermissionTypes.Delete}";

    /// <summary>Request, edit and approve resume parses.</summary>
    public const string Parse = $"{GroupName}.{PermissionTypes.Parse}";
}
