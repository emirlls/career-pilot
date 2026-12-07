namespace CareerPilot.AiServices.Models;

public sealed record ChatCompletionResult(string? ModelName, string? Content, AiServiceFailure? Failure)
{
    public bool Succeeded => Failure is null;

    public static ChatCompletionResult Success(string modelName, string content) => new(modelName, content, null);

    public static ChatCompletionResult Failed(AiServiceFailure failure) => new(null, null, failure);
}
