using System.Collections.Generic;

namespace CareerPilot.Models.Matching;

/// <summary>
/// What a match may read from a resume. Deliberately without name, contact details, birth date, photo, own
/// location, summary or any other personal attribute: they cannot influence the score because they are not here.
/// </summary>
public record MatchCandidate(
    IReadOnlyList<MatchCandidateSkill> Skills,
    IReadOnlyList<MatchCandidateExperience> Experiences,
    IReadOnlyList<MatchCandidateEducation> Education,
    IReadOnlyList<MatchCandidateLanguage> Languages,
    IReadOnlyList<string> Certifications,
    MatchCandidatePreferences Preferences
);
