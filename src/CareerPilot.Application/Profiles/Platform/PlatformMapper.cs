using System;
using System.Collections.Generic;
using CareerPilot.Dtos.Platform;
using CareerPilot.Entities.Companies;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Talent;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.TenantManagement;

namespace CareerPilot.Profiles.Platform;

public class PlatformMapper : ITransientDependency
{
    public PlatformCompanyDto ToDto(
        Tenant tenant,
        IReadOnlyDictionary<Guid, int> memberCounts,
        IReadOnlyDictionary<Guid, long> jobCounts,
        IReadOnlyDictionary<Guid, long> candidateCounts
    )
    {
        return new PlatformCompanyDto(
            tenant.Id,
            tenant.Name,
            tenant.CreationTime,
            memberCounts.GetValueOrDefault(tenant.Id),
            jobCounts.GetValueOrDefault(tenant.Id),
            candidateCounts.GetValueOrDefault(tenant.Id)
        );
    }

    public PlatformCompanyMemberDto ToDto(CompanyMembership membership, IdentityUser? user)
    {
        return new PlatformCompanyMemberDto(
            membership.UserId,
            user?.UserName,
            user?.Email,
            FullName(user),
            membership.Role,
            membership.JoinedAt,
            membership.IsActive
        );
    }

    public PlatformUserDto ToDto(IdentityUser user)
    {
        return new PlatformUserDto(
            user.Id,
            user.UserName,
            user.Email,
            user.Name,
            user.Surname,
            user.IsActive,
            user.EmailConfirmed,
            user.CreationTime
        );
    }

    public PlatformUserMembershipDto ToDto(CompanyMembership membership, string? companyName)
    {
        return new PlatformUserMembershipDto(membership.TenantId!.Value, companyName, membership.Role, membership.JoinedAt);
    }

    public PlatformResumeDocumentDto ToDto(ResumeDocument document)
    {
        return new PlatformResumeDocumentDto(document.Id, document.FileName, document.SizeInBytes, document.UploadedAt, document.IsDefault);
    }

    public PlatformJobApplicationDto ToDto(JobApplication application)
    {
        return new PlatformJobApplicationDto(
            application.Id,
            application.Position,
            application.CompanyName,
            application.Stage,
            application.AppliedAt,
            application.CreationTime
        );
    }

    public PlatformJobDto ToDto(Job job, string? tenantName, string? ownerUserName)
    {
        return new PlatformJobDto(
            job.Id,
            job.Title,
            job.CompanyName,
            job.TenantId,
            tenantName,
            job.OwnerUserId,
            ownerUserName,
            job.Status,
            job.Location,
            job.PublishedAt,
            job.CreationTime
        );
    }

    public PlatformCandidateDto ToDto(Candidate candidate, string? tenantName)
    {
        return new PlatformCandidateDto(
            candidate.Id,
            candidate.TenantId!.Value,
            tenantName,
            candidate.FullName,
            candidate.Email,
            candidate.Headline,
            candidate.Status,
            candidate.CreationTime
        );
    }

    public PlatformCandidateResumeDto ToDto(CandidateResume resume)
    {
        return new PlatformCandidateResumeDto(resume.Id, resume.Version, resume.FileName, resume.SizeInBytes, resume.UploadedAt);
    }

    private static string? FullName(IdentityUser? user)
    {
        var fullName = $"{user?.Name} {user?.Surname}".Trim();
        return fullName.Length == 0 ? null : fullName;
    }
}
