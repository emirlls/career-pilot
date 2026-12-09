using System.Linq;
using System.Reflection;
using CareerPilot.Controllers.JobApplications;
using CareerPilot.Services.JobApplications;
using Microsoft.AspNetCore.Mvc;
using Shouldly;
using Xunit;

namespace CareerPilot.Jobs;

/// <summary>
/// An application reaches the company as a pipeline entry that the applicant does not own. Deleting only the
/// applicant's own record left that entry behind, so applying again was refused as a duplicate; an application is
/// therefore never deleted by its owner, who withdraws it by moving it to the withdrawn stage instead.
/// </summary>
public class JobApplicationDeletionTests
{
    [Fact]
    public void The_application_service_offers_no_way_to_delete_an_application()
    {
        typeof(IJobApplicationAppService).GetMethods().ShouldNotContain(m => m.Name.StartsWith("Delete"));
    }

    [Fact]
    public void The_api_exposes_no_delete_endpoint_for_applications()
    {
        typeof(JobApplicationController)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .ShouldNotContain(m => m.GetCustomAttributes<HttpDeleteAttribute>().Any());
    }
}
