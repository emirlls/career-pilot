using System.Text.Json;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Talent;
using CareerPilot.Extensions;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.Candidates;

public class CandidateMapper : ITransientDependency
{
    public CandidateDto ToDto(Candidate candidate)
    {
        return new CandidateDto(
            candidate.Id,
            candidate.FullName,
            candidate.Email,
            candidate.Phone,
            candidate.Location,
            candidate.Headline,
            candidate.Source,
            candidate.SourceDetail,
            candidate.GetTags(),
            candidate.Status,
            candidate.CurrentResumeId,
            candidate.CreationTime,
            candidate.LastModificationTime
        );
    }

    /// <param name="includeContent">Adds the draft and the extracted text (single-resume answers only).</param>
    public CandidateResumeDto ToDto(Candidate candidate, CandidateResume resume, bool includeContent = false, string? extractedText = null)
    {
        return new CandidateResumeDto(
            resume.Id,
            resume.CandidateId,
            resume.Version,
            resume.FileName,
            resume.ContentType,
            resume.SizeInBytes,
            resume.Sha256,
            resume.UploadedAt,
            resume.UploadedByUserId,
            resume.ParseStatus,
            resume.FailureCode,
            resume.AttemptCount,
            resume.ParsedAt,
            resume.ModelName,
            resume.PromptVersion,
            resume.ApprovedAt,
            resume.ApprovedByUserId,
            resume.IndexStatus,
            resume.IndexFailureCode,
            resume.IndexedAt,
            candidate.CurrentResumeId == resume.Id,
            includeContent ? DeserializeResult(resume.ParsedResultJson) : null,
            includeContent ? extractedText : null
        );
    }

    public CandidateNoteDto ToDto(CandidateNote note)
    {
        return new CandidateNoteDto(
            note.Id, note.CandidateId, note.AuthorUserId, note.Content, note.CreationTime, note.LastModificationTime, note.LastEditedByUserId);
    }

    public TalentAuditEntryDto ToDto(TalentAuditEntry entry)
    {
        return new TalentAuditEntryDto(
            entry.Id, entry.CandidateId, entry.ActorUserId, entry.Action, entry.OccurredAt, entry.TargetId, entry.Details);
    }

    public string SerializeResult(ParsedResumeDto result)
    {
        var json = JsonSerializer.Serialize(result, JsonSerializerOptionsProvider.Web);
        return json.Length <= ResumeParseConstants.ParsedResultJsonMaxLength
            ? json
            : throw new BusinessException(ExceptionCodes.CandidateResume.InvalidDraft);
    }

    /// <returns><c>null</c> when there is no draft or it cannot be read.</returns>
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
        catch (JsonException)
        {
            return null;
        }
    }
}
