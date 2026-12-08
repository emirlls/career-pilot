namespace CareerPilot.AiServices.Models;

/// <param name="Code">An <see cref="CareerPilot.Constants.ExceptionCodes"/> value stored on the failed record.</param>
/// <param name="IsTransient">Whether trying again later can succeed (runtime busy, unavailable or timed out).</param>
public sealed record AiServiceFailure(string Code, bool IsTransient);
