using System.Text.Json;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Entities.Jobs;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Jobs;

public sealed class JobMapper : ITransientDependency
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public JobDto ToDto(Job job) => new(
        job.Id, job.TenantId, job.Title, job.CompanyName, job.Description,
        Deserialize(job.RequiredSkillsJson), Deserialize(job.PreferredSkillsJson),
        Deserialize(job.LanguageRequirementsJson), job.MinimumExperienceYears,
        job.MaximumExperienceYears, job.Location, job.WorkMode, job.EmploymentType,
        job.PublishedAt, job.ClosingAt, job.SourceUrl, job.Status, job.CreationTime);

    public string Serialize(IEnumerable<string>? values, int maximumCount)
    {
        var normalized = (values ?? []).Select(value => value?.Trim() ?? string.Empty)
            .Where(value => value.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (normalized.Length > maximumCount || normalized.Any(value => value.Length > 200))
            throw new Volo.Abp.BusinessException(CareerPilot.Constants.ExceptionCodes.Job.InvalidInput);
        return JsonSerializer.Serialize(normalized, JsonOptions);
    }

    private static IReadOnlyList<string> Deserialize(string value) =>
        JsonSerializer.Deserialize<string[]>(value, JsonOptions) ?? [];
}
