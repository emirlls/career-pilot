using System.Linq;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Entities.Interviews;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;

namespace CareerPilot.Extensions;

/// <summary>Aggregate "details" = its child collections; one place defines what a full aggregate is.</summary>
public static class CareerPilotQueryableExtensions
{
    public static IQueryable<JobApplication> IncludeDetails(this IQueryable<JobApplication> query, bool include = true)
    {
        return !include ? query : query.Include(a => a.StageHistory);
    }

    public static IQueryable<InterviewPractice> IncludeDetails(this IQueryable<InterviewPractice> query, bool include = true)
    {
        return !include ? query : query.Include(p => p.Questions);
    }

    public static IQueryable<PipelineEntry> IncludeDetails(this IQueryable<PipelineEntry> query, bool include = true)
    {
        return !include ? query : query.Include(e => e.StageChanges);
    }

    /// <summary>Split into one query per section so five collections do not multiply into a cartesian result.</summary>
    public static IQueryable<IndividualProfile> IncludeDetails(this IQueryable<IndividualProfile> query, bool include = true)
    {
        return !include
            ? query
            : query
                .Include(p => p.Experiences)
                .Include(p => p.Education)
                .Include(p => p.Skills)
                .Include(p => p.Languages)
                .Include(p => p.Certifications)
                .AsSplitQuery();
    }
}
