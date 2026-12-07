using System.Collections.Generic;
using System.Text.Json;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Documents;
using CareerPilot.Extensions;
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
}
