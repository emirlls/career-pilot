using System.Collections.Generic;

namespace CareerPilot.Dtos.Documents;

/// <summary>The structured resume draft. Every value should be traceable to the resume text through its evidence.</summary>
public record ParsedResumeDto(
    string? FullName,
    string? Headline,
    string? Summary,
    string? Location,
    IReadOnlyList<ResumeExperienceDto> Experiences,
    IReadOnlyList<ResumeEducationDto> Education,
    IReadOnlyList<ResumeSkillDto> Skills,
    IReadOnlyList<ResumeLanguageDto> Languages,
    IReadOnlyList<string> Certifications
);
