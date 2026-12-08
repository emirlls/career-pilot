using System;
using System.Threading.Tasks;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Enums;
using CareerPilot.Managers.Jobs;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Talent;
using CareerPilot.Security;
using CareerPilot.Talent;
using Shouldly;
using Xunit;

namespace CareerPilot.Platform;

/// <summary>The cross-tenant reads platform administration is built on, and removing a job with what hangs on it.</summary>
public class PlatformQueryTests : TalentTestBase
{
    private static readonly JobSaveDto CompanyJob = new(".NET Developer", "Acme", "ABP ve PostgreSQL", ["C#"], null, null,
        2, null, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    private static readonly JobSaveDto PersonalJob = new("Frontend Developer", "Globex", "React", ["TypeScript"], null, null,
        null, null, null, JobWorkMode.Remote, EmploymentType.FullTime, null, null);

    private IJobRepository JobRepository => GetRequiredService<IJobRepository>();
    private ICandidateRepository CandidateRepository => GetRequiredService<ICandidateRepository>();

    private Task InUnitOfWorkAsync(Func<Task> action)
    {
        return WithUnitOfWorkAsync(async () =>
        {
            await action();
            return true;
        });
    }

    [Fact]
    public async Task Jobs_of_every_company_and_individual_are_listed_from_the_host_side()
    {
        await JoinAsync(CompanyB, TestUsers.Ayse, CompanyRole.Recruiter);
        JobDto jobA, jobB;
        using (InCompany(CompanyA))
        {
            jobA = await JobAppService.CreateCompanyAsync(CompanyJob);
            await JobAppService.PublishCompanyAsync(jobA.Id);
        }

        using (InCompany(CompanyB))
        {
            jobB = await JobAppService.CreateCompanyAsync(CompanyJob with { Title = "Data Engineer" });
        }

        var personal = await JobAppService.CreatePersonalAsync(PersonalJob);

        await InUnitOfWorkAsync(async () =>
        {
            (await JobRepository.GetCountAcrossTenantsAsync(null, null, null, null)).ShouldBe(3);
            (await JobRepository.GetCountAcrossTenantsAsync(null, null, isPersonal: true, null)).ShouldBe(1);
            (await JobRepository.GetCountAcrossTenantsAsync(null, JobStatus.Published, isPersonal: false, null)).ShouldBe(1);
            (await JobRepository.GetListAcrossTenantsAsync("DATA eng", null, null, null, 0, 10)).ShouldHaveSingleItem().Id.ShouldBe(jobB.Id);
            (await JobRepository.GetListAcrossTenantsAsync(null, null, null, CompanyA, 0, 10)).ShouldHaveSingleItem().Id.ShouldBe(jobA.Id);
            (await JobRepository.FindAcrossTenantsAsync(personal.Id)).ShouldNotBeNull().IsPersonal.ShouldBeTrue();

            var counts = await JobRepository.GetCountsByTenantAcrossTenantsAsync([CompanyA, CompanyB]);
            counts[CompanyA].ShouldBe(1);
            counts[CompanyB].ShouldBe(1);
        });
    }

    [Fact]
    public async Task Candidates_of_every_company_are_listed_and_counted_per_company()
    {
        await JoinAsync(CompanyB, TestUsers.Ayse, CompanyRole.Recruiter);
        using (InCompany(CompanyA))
        {
            await CreateCandidateAsync("Zeynep Kaya");
            await CreateCandidateAsync("Ali Demir");
        }

        using (InCompany(CompanyB))
        {
            await CreateCandidateAsync("Elif Şahin");
        }

        await InUnitOfWorkAsync(async () =>
        {
            (await CandidateRepository.GetCountAcrossTenantsAsync(null, null)).ShouldBe(3);
            (await CandidateRepository.GetCountAcrossTenantsAsync(null, CompanyB)).ShouldBe(1);
            (await CandidateRepository.GetListAcrossTenantsAsync("ali", null, 0, 10)).ShouldHaveSingleItem().FullName.ShouldBe("Ali Demir");

            var counts = await CandidateRepository.GetCountsByTenantAcrossTenantsAsync([CompanyA, CompanyB]);
            counts[CompanyA].ShouldBe(2);
            counts[CompanyB].ShouldBe(1);
        });
    }

    [Fact]
    public async Task Deleting_a_company_job_removes_its_pipeline_entries()
    {
        using var company = InCompany(CompanyA);
        var job = await JobAppService.CreateCompanyAsync(CompanyJob);
        var candidate = await CreateCandidateAsync();
        await TalentPipelineAppService.AddAsync(new PipelineEntryCreateDto(candidate.Id, job.Id));

        await InUnitOfWorkAsync(async () =>
        {
            var entity = await JobRepository.GetAsync(job.Id);
            await GetRequiredService<JobManager>().DeleteAsync(entity);
        });

        await InUnitOfWorkAsync(async () =>
        {
            (await JobRepository.FindAsync(job.Id)).ShouldBeNull();
            (await GetRequiredService<IPipelineEntryRepository>().GetListByJobAsync(job.Id, stage: null)).ShouldBeEmpty();
            (await CandidateRepository.FindAsync(candidate.Id)).ShouldNotBeNull();
        });
    }
}
