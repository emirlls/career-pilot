using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Documents;
using CareerPilot.Extensions;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.Documents;

public class ResumeParseMapper : ITransientDependency
{
    public ResumeParseDto ToDto(ResumeParse parse, string? extractedText)
    {
        return new ResumeParseDto(
            parse.Id,
            parse.ResumeDocumentId,
            parse.Version,
            parse.Status,
            extractedText,
            DeserializeResult(parse.ParsedResultJson),
            parse.ModelName,
            parse.PromptVersion,
            parse.FailureCode,
            parse.AttemptCount,
            parse.CreationTime,
            parse.CompletedAt,
            parse.ProfileAppliedAt,
            DeserializeAppliedFields(parse.ProfileAppliedFieldsJson)
        );
    }

    public ResumeParseSummaryDto ToSummaryDto(ResumeParse parse)
    {
        return new ResumeParseSummaryDto(
            parse.Id,
            parse.ResumeDocumentId,
            parse.Version,
            parse.Status,
            parse.FailureCode,
            parse.AttemptCount,
            parse.CreationTime,
            parse.CompletedAt
        );
    }

    public string SerializeResult(ParsedResumeDto result)
    {
        var json = JsonSerializer.Serialize(result, JsonSerializerOptionsProvider.Web);
        if (json.Length > ResumeParseConstants.ParsedResultJsonMaxLength)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
        }

        return json;
    }

    public ParsedResumeDto? DeserializeResult(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ParsedResumeDto>(json, JsonSerializerOptionsProvider.Web);
        }
        catch (JsonException exception)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.ProcessingFailed, innerException: exception);
        }
    }

    private static IReadOnlyList<string> DeserializeAppliedFields(string json)
    {
        return JsonSerializer.Deserialize<string[]>(json, JsonSerializerOptionsProvider.Web) ?? [];
    }

    /// <summary>
    /// The part of an approved draft the user chose to keep. Entries the profile cannot hold without a required value
    /// (an experience without company or title, education without institution) are left out.
    /// </summary>
    public ResumeProfileImport ToProfileImport(ParsedResumeDto result, ResumeParseApproveDto selection)
    {
        var experiences = !selection.ApplyExperiences
            ? []
            : result.Experiences
                .Where(e => !string.IsNullOrWhiteSpace(e.Company) && !string.IsNullOrWhiteSpace(e.Title))
                .Select(e => new ProfileExperienceData(e.Company!, e.Title!, e.StartDate, e.EndDate, e.IsCurrent, e.Description))
                .ToList();
        var education = !selection.ApplyEducation
            ? []
            : result.Education
                .Where(e => !string.IsNullOrWhiteSpace(e.Institution))
                .Select(e => new ProfileEducationData(e.Institution!, e.Degree, e.Field, e.StartDate, e.EndDate))
                .ToList();
        var languages = !selection.ApplyLanguages
            ? []
            : result.Languages
                .Where(l => !string.IsNullOrWhiteSpace(l.Name))
                .Select(l => new ProfileLanguageData(l.Name, l.Level))
                .ToList();
        var certifications = !selection.ApplyCertifications
            ? []
            : result.Certifications
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => new ProfileCertificationData(name, null, null))
                .ToList();

        var parsedSkills = result.Skills.Select(s => s.Name).Where(name => !string.IsNullOrWhiteSpace(name));
        var selectedSkillKeys = selection.SkillNames?.Select(name => name.ToComparisonKey()).ToHashSet();
        var skills = selectedSkillKeys is null
            ? parsedSkills.ToList()
            : parsedSkills.Where(name => selectedSkillKeys.Contains(name.ToComparisonKey())).ToList();

        return new ResumeProfileImport(
            result.FullName,
            result.Headline,
            result.Location,
            result.Summary,
            new ProfileDetailsData(experiences, education, skills, languages, certifications)
        );
    }
}
