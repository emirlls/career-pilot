using System.Collections.Generic;
using System.Linq;
using System.Net;
using CareerPilot.Constants;
using Volo.Abp.Reflection;

namespace CareerPilot.ExceptionHandling;

/// <summary>
/// HTTP status of every business error code. ABP answers unmapped business exceptions with 403, which would
/// hide validation-like errors, so every code defaults to 400 unless it is listed here.
/// </summary>
public static class CareerPilotHttpStatusCodes
{
    private static readonly IReadOnlyDictionary<string, HttpStatusCode> Overrides = new Dictionary<string, HttpStatusCode>
    {
        // The caller is not allowed to act on the resource.
        [ExceptionCodes.CompanyMembership.OwnerRequired] = HttpStatusCode.Forbidden,
        [ExceptionCodes.CompanyInvitation.EmailMismatch] = HttpStatusCode.Forbidden,
        [ExceptionCodes.CompanyInvitation.VerifiedUserEmailRequired] = HttpStatusCode.Forbidden,
        [ExceptionCodes.Consent.Required] = HttpStatusCode.Forbidden,
        [ExceptionCodes.CompanyMembership.MembershipRequired] = HttpStatusCode.Forbidden,
        [ExceptionCodes.CandidateNote.AuthorRequired] = HttpStatusCode.Forbidden,
        [ExceptionCodes.Evaluation.EvaluatorRequired] = HttpStatusCode.Forbidden,

        // Unknown records, links or files.
        [ExceptionCodes.IndividualProfile.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.CompanyInvitation.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.CompanyInvitation.TenantNotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.AiTask.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.ResumeDocument.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.ResumeParse.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Job.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.JobApplication.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.JobApplication.JobNotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.MyAccount.UserNotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.JobMatch.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.CareerNote.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.InterviewPractice.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.InterviewPractice.QuestionNotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Candidate.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.CandidateResume.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.CandidateNote.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Pipeline.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Evaluation.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Platform.CompanyNotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Platform.UserNotFound] = HttpStatusCode.NotFound,

        // Links that existed but can no longer be used.
        [ExceptionCodes.CompanyInvitation.Expired] = HttpStatusCode.Gone,
        [ExceptionCodes.CompanyInvitation.Revoked] = HttpStatusCode.Gone,
        [ExceptionCodes.CompanyInvitation.AlreadyAccepted] = HttpStatusCode.Gone,
        [ExceptionCodes.Account.InvalidEmailConfirmationLink] = HttpStatusCode.Gone,

        // Valid request that conflicts with the current state.
        [ExceptionCodes.CompanyMembership.AlreadyActive] = HttpStatusCode.Conflict,
        [ExceptionCodes.AiTask.InvalidState] = HttpStatusCode.Conflict,
        [ExceptionCodes.ResumeParse.InvalidState] = HttpStatusCode.Conflict,
        [ExceptionCodes.Job.InvalidState] = HttpStatusCode.Conflict,
        [ExceptionCodes.JobApplication.InvalidStage] = HttpStatusCode.Conflict,
        [ExceptionCodes.JobApplication.AlreadyApplied] = HttpStatusCode.Conflict,
        [ExceptionCodes.Consent.OutdatedVersion] = HttpStatusCode.Conflict,
        [ExceptionCodes.MyAccount.LastCompanyOwner] = HttpStatusCode.Conflict,
        [ExceptionCodes.JobMatch.InvalidState] = HttpStatusCode.Conflict,
        [ExceptionCodes.JobMatch.ResumeNotApproved] = HttpStatusCode.Conflict,
        [ExceptionCodes.JobMatch.JobHasNoRequirements] = HttpStatusCode.Conflict,
        [ExceptionCodes.CareerNote.LimitReached] = HttpStatusCode.Conflict,
        [ExceptionCodes.InterviewPractice.InvalidState] = HttpStatusCode.Conflict,
        [ExceptionCodes.Candidate.Archived] = HttpStatusCode.Conflict,
        [ExceptionCodes.CandidateResume.InvalidState] = HttpStatusCode.Conflict,
        [ExceptionCodes.Pipeline.AlreadyExists] = HttpStatusCode.Conflict,
        [ExceptionCodes.Pipeline.InvalidStage] = HttpStatusCode.Conflict,
        [ExceptionCodes.TalentSearch.JobHasNoCriteria] = HttpStatusCode.Conflict,
        [ExceptionCodes.Platform.CompanyNameTaken] = HttpStatusCode.Conflict,

        // Uploaded files.
        [ExceptionCodes.ResumeDocument.TooLarge] = HttpStatusCode.RequestEntityTooLarge,
        [ExceptionCodes.ResumeDocument.UnsupportedFormat] = HttpStatusCode.UnsupportedMediaType,

        // The local AI runtime; these codes are mostly stored on failed tasks and parses.
        [ExceptionCodes.LocalAiService.Unavailable] = HttpStatusCode.ServiceUnavailable,
        [ExceptionCodes.LocalAiService.Timeout] = HttpStatusCode.GatewayTimeout,
        [ExceptionCodes.LocalAiService.InvalidResponse] = HttpStatusCode.BadGateway,
        [ExceptionCodes.LocalAiService.UnprocessableDocument] = HttpStatusCode.UnprocessableEntity,
        [ExceptionCodes.ResumeParse.ProcessingFailed] = HttpStatusCode.InternalServerError
    };

    public static IEnumerable<(string Code, HttpStatusCode StatusCode)> GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(ExceptionCodes))
            .Select(code => (code, Overrides.GetValueOrDefault(code, HttpStatusCode.BadRequest)));
    }
}
