using System.Text.Json;
using System.Text.RegularExpressions;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Documents;
using CareerPilot.Managers.Documents;
using CareerPilot.Repositories.Profiles;
using CareerPilot.Repositories.Documents;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.Documents;

public class ResumeParseAppService : CareerPilotAppService, IResumeParseAppService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly Regex ResumeDatePattern = new(@"^\d{4}(-(0[1-9]|1[0-2]))?$", RegexOptions.Compiled);

    private readonly IResumeDocumentRepository resumeDocumentRepository;
    private readonly IResumeParseRepository resumeParseRepository;
    private readonly ResumeDocumentStorageManager resumeDocumentStorageManager;
    private readonly IIndividualProfileRepository individualProfileRepository;

    public ResumeParseAppService(
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        ResumeDocumentStorageManager resumeDocumentStorageManager,
        IIndividualProfileRepository individualProfileRepository)
    {
        this.resumeDocumentRepository = resumeDocumentRepository;
        this.resumeParseRepository = resumeParseRepository;
        this.resumeDocumentStorageManager = resumeDocumentStorageManager;
        this.individualProfileRepository = individualProfileRepository;
    }

    public async Task<ResumeParseDto> RequestAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var document = await resumeDocumentRepository.FindOwnedAsync(resumeDocumentId, userId, cancellationToken)
            ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
        var version = document.StartNextParseVersion();
        await resumeDocumentRepository.UpdateAsync(document, autoSave: true, cancellationToken);

        var parse = new ResumeParse(GuidGenerator.Create(), document.Id, userId, version, Clock.Now);
        await resumeParseRepository.InsertAsync(parse, autoSave: true, cancellationToken);
        return ToDto(parse, null, null);
    }

    public async Task<ResumeParseDto> GetAsync(Guid parseId, CancellationToken cancellationToken = default)
    {
        var parse = await GetOwnedParseAsync(parseId, cancellationToken);
        return await ToDtoAsync(parse, cancellationToken);
    }

    public async Task<ResumeParseDto> UpdateDraftAsync(
        Guid parseId,
        UpdateResumeParseDraftDto input,
        CancellationToken cancellationToken = default)
    {
        ValidateDraft(input.Result);
        var parse = await GetOwnedParseAsync(parseId, cancellationToken);
        var resultJson = JsonSerializer.Serialize(input.Result, JsonOptions);
        if (resultJson.Length > 128_000)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
        }

        parse.UpdateDraft(resultJson);
        await resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
        return await ToDtoAsync(parse, cancellationToken);
    }

    public async Task<ResumeParseDto> ApproveAsync(Guid parseId, CancellationToken cancellationToken = default)
    {
        var parse = await GetOwnedParseAsync(parseId, cancellationToken);
        var parsedResume = DeserializeResult(parse.ParsedResultJson);
        ValidateDraft(parsedResume);
        var appliedFields = await ApplyProfileDataIfMissingAsync(
            CurrentUser.GetId(), parsedResume!, cancellationToken);
        parse.Approve(Clock.Now, appliedFields);
        await resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
        return await ToDtoAsync(parse, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> ApplyProfileDataIfMissingAsync(
        Guid userId, ParsedResumeDto parsedResume, CancellationToken cancellationToken)
    {
        var profile = await individualProfileRepository.FindByUserIdAsync(userId, cancellationToken);
        var isNewProfile = profile is null;
        var appliedFields = new List<string>(5);
        if (profile is null)
        {
            var nameParts = (parsedResume.FullName ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (nameParts.Length < 2 || nameParts[0].Length > 100)
                return [];

            var lastName = string.Join(' ', nameParts.Skip(1));
            if (lastName.Length > 100)
                return [];

            profile = new CareerPilot.Entities.Profiles.IndividualProfile(
                GuidGenerator.Create(), userId, nameParts[0], lastName);
            await individualProfileRepository.InsertAsync(profile, cancellationToken: cancellationToken);
            appliedFields.Add("firstName");
            appliedFields.Add("lastName");
        }

        var profileFieldsApplied = profile.ApplyResumeDataIfMissing(
            parsedResume.Headline, parsedResume.Location, parsedResume.Summary);
        appliedFields.AddRange(profileFieldsApplied);
        if (!isNewProfile && profileFieldsApplied.Count > 0)
            await individualProfileRepository.UpdateAsync(profile, cancellationToken: cancellationToken);
        return appliedFields;
    }

    private async Task<ResumeParse> GetOwnedParseAsync(Guid parseId, CancellationToken cancellationToken) =>
        await resumeParseRepository.FindOwnedAsync(parseId, CurrentUser.GetId(), cancellationToken)
        ?? throw new BusinessException(ExceptionCodes.ResumeParse.NotFound);

    private async Task<ResumeParseDto> ToDtoAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        string? extractedText = null;
        if (!string.IsNullOrWhiteSpace(parse.ExtractedTextBlobName))
        {
            await using var stream = await resumeDocumentStorageManager.GetAsync(
                parse.ExtractedTextBlobName, cancellationToken);
            using var reader = new StreamReader(stream);
            extractedText = await reader.ReadToEndAsync(cancellationToken);
        }

        return ToDto(parse, extractedText, DeserializeResult(parse.ParsedResultJson));
    }

    private static ResumeParseDto ToDto(ResumeParse parse, string? extractedText, ParsedResumeDto? parsedResume) => new(
        parse.Id,
        parse.ResumeDocumentId,
        parse.Version,
        parse.Status,
        extractedText,
        parsedResume,
        parse.ModelName,
        parse.PromptVersion,
        parse.FailureCode,
        parse.AttemptCount,
        parse.CreationTime,
        parse.CompletedAt,
        parse.ProfileAppliedAt,
        DeserializeAppliedProfileFields(parse.ProfileAppliedFieldsJson));

    private static IReadOnlyList<string> DeserializeAppliedProfileFields(string fieldsJson) =>
        JsonSerializer.Deserialize<string[]>(fieldsJson, JsonOptions) ?? [];

    private static ParsedResumeDto? DeserializeResult(string? resultJson)
    {
        if (string.IsNullOrWhiteSpace(resultJson))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ParsedResumeDto>(resultJson, JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.ProcessingFailed, innerException: exception);
        }
    }

    private static void ValidateDraft(ParsedResumeDto? draft)
    {
        if (draft is null || draft.Experiences is null || draft.Education is null || draft.Skills is null ||
            draft.Languages is null || draft.Certifications is null ||
            draft.Experiences.Count > 100 || draft.Education.Count > 100 || draft.Skills.Count > 100 ||
            draft.Languages.Count > 50 || draft.Certifications.Count > 100 ||
            draft.FullName?.Length > 200 || draft.Headline?.Length > 300 || draft.Summary?.Length > 4_000 ||
            draft.Location?.Length > 200)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
        }

        foreach (var experience in draft.Experiences)
        {
            if (experience is null || experience.Skills is null || experience.Skills.Count > 50 ||
                !ValidDate(experience.StartDate) || !ValidDate(experience.EndDate) ||
                DateRangeIsInvalid(experience.StartDate, experience.EndDate) ||
                (experience.IsCurrent && experience.EndDate is not null) ||
                experience.Company?.Length > 200 || experience.Title?.Length > 200 ||
                experience.Description?.Length > 4_000 || experience.Evidence?.Length > 1_000 ||
                experience.Skills.Any(skill => skill is null || skill.Length > 100))
            {
                throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
            }
        }

        foreach (var education in draft.Education)
        {
            if (education is null || !ValidDate(education.StartDate) || !ValidDate(education.EndDate) ||
                DateRangeIsInvalid(education.StartDate, education.EndDate) ||
                education.Institution?.Length > 200 || education.Degree?.Length > 200 ||
                education.Field?.Length > 200 || education.Evidence?.Length > 1_000)
            {
                throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
            }
        }

        foreach (var skill in draft.Skills)
        {
            if (skill is null || string.IsNullOrWhiteSpace(skill.Name) || skill.Name.Length > 100 ||
                skill.Category is not ("technical" or "language" or "tool" or "other") ||
                skill.Evidence?.Length > 1_000 || skill.Confidence is < 0 or > 1)
            {
                throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
            }
        }

        if (draft.Languages.Any(language => language is null || string.IsNullOrWhiteSpace(language.Name) ||
                language.Name.Length > 100 || language.Level?.Length > 100 || language.Evidence?.Length > 1_000) ||
            draft.Certifications.Any(certification => certification is null || certification.Length > 500))
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
        }
    }

    private static bool ValidDate(string? value) =>
        value is null || (value.Length <= 7 && ResumeDatePattern.IsMatch(value));

    private static bool DateRangeIsInvalid(string? startDate, string? endDate)
    {
        if (startDate is null || endDate is null)
        {
            return false;
        }

        var normalizedStart = startDate.Length == 4 ? startDate + "-01" : startDate;
        var normalizedEnd = endDate.Length == 4 ? endDate + "-12" : endDate;
        return string.CompareOrdinal(normalizedEnd, normalizedStart) < 0;
    }
}
