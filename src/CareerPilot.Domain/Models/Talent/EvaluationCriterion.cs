namespace CareerPilot.Models.Talent;

/// <param name="Rating">1 (weak) to 5 (strong), the evaluator's own judgement of this criterion.</param>
public record EvaluationCriterion(string Name, int Rating, string? Comment);
