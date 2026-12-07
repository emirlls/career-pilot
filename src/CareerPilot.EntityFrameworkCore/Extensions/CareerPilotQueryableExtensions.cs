using System.Linq;
using CareerPilot.Entities.JobApplications;
using Microsoft.EntityFrameworkCore;

namespace CareerPilot.Extensions;

/// <summary>Aggregate "details" = its child collections; one place defines what a full aggregate is.</summary>
public static class CareerPilotQueryableExtensions
{
    public static IQueryable<JobApplication> IncludeDetails(this IQueryable<JobApplication> query, bool include = true)
    {
        return !include ? query : query.Include(a => a.StageHistory);
    }
}
