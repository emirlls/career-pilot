namespace CareerPilot.Dtos.Documents;

/// <param name="Category">One of technical, language, tool or other.</param>
/// <param name="Confidence">The model's confidence between 0 and 1.</param>
public record ResumeSkillDto(string Name, string Category, string? Evidence, double Confidence);
