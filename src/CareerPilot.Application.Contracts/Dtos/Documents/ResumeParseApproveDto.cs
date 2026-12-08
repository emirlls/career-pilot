using System.Collections.Generic;

namespace CareerPilot.Dtos.Documents;

/// <summary>Which parts of the approved draft go into the profile; empty profile fields are always filled.</summary>
/// <param name="SkillNames">The parsed skills to add; null adds every parsed skill, an empty list adds none.</param>
public record ResumeParseApproveDto(
    bool ApplyExperiences = true,
    bool ApplyEducation = true,
    bool ApplyLanguages = true,
    bool ApplyCertifications = true,
    IReadOnlyList<string>? SkillNames = null
);
