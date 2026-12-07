using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Entities.Jobs;
using CareerPilot.Extensions;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.Jobs;

public class JobMapper : ITransientDependency
{
    public JobDto ToDto(Job job)
    {
        return new JobDto(
            job.Id,
            job.TenantId,
            job.Title,
            job.CompanyName,
            job.Description,
            DeserializeList(job.RequiredSkillsJson),
            DeserializeList(job.PreferredSkillsJson),
            DeserializeList(job.LanguageRequirementsJson),
            job.MinimumExperienceYears,
            job.MaximumExperienceYears,
            job.Location,
            job.WorkMode,
            job.EmploymentType,
            job.PublishedAt,
            job.ClosingAt,
            job.SourceUrl,
            job.Status,
            job.CreationTime
        );
    }

    /// <summary>Stores a list trimmed and without blank or duplicate (case-insensitive) values.</summary>
    public string SerializeList(IEnumerable<string>? values)
    {
        var normalized = (values ?? [])
            .Select(value => value.TrimToNull())
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return JsonSerializer.Serialize(normalized, JsonSerializerOptionsProvider.Web);
    }

    private static IReadOnlyList<string> DeserializeList(string json)
    {
        return JsonSerializer.Deserialize<string[]>(json, JsonSerializerOptionsProvider.Web) ?? [];
    }
}
