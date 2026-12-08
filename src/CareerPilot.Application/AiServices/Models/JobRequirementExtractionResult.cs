using CareerPilot.Dtos.Jobs;

namespace CareerPilot.AiServices.Models;

public sealed record JobRequirementExtractionResult(string? ModelName, JobRequirementsDto? Requirements, AiServiceFailure? Failure)
{
    public bool Succeeded => Failure is null;

    public static JobRequirementExtractionResult Success(string modelName, JobRequirementsDto requirements) => new(modelName, requirements, null);

    public static JobRequirementExtractionResult Failed(AiServiceFailure failure) => new(null, null, failure);
}
