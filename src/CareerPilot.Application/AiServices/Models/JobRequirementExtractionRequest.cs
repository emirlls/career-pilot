namespace CareerPilot.AiServices.Models;

/// <summary>The posting text as it was when the extraction was requested; stored as the task input.</summary>
public sealed record JobRequirementExtractionRequest(string Title, string Description);
