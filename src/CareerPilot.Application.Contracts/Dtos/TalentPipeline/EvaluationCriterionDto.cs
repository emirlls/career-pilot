namespace CareerPilot.Dtos.TalentPipeline;

/// <param name="Rating">1 (weak) to 5 (strong).</param>
public record EvaluationCriterionDto(string Name, int Rating, string? Comment);
