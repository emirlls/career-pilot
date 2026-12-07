using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.Constants;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace CareerPilot.HealthChecks;

/// <summary>
/// Asks the local AI service whether its model is loaded and answering. Reported on <c>/health/ready</c> only:
/// the API keeps serving (AI work just waits in the queue) while the model is still being pulled or restarted.
/// </summary>
public class LocalAiHealthCheck : IHealthCheck
{
    public const string HttpClientName = LocalAiServiceConstants.HealthCheckName;

    private readonly IHttpClientFactory _iHttpClientFactory;
    private readonly IOptions<LocalAiServiceOptions> _iOptions;

    public LocalAiHealthCheck(IHttpClientFactory httpClientFactory, IOptions<LocalAiServiceOptions> options)
    {
        _iHttpClientFactory = httpClientFactory;
        _iOptions = options;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _iHttpClientFactory.CreateClient(HttpClientName);
            var readinessUri = new Uri(LocalAiServiceUrlValidator.Validate(_iOptions.Value.BaseUrl), LocalAiServiceConstants.ReadinessPath);
            using var response = await client.GetAsync(readinessUri, cancellationToken);

            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy($"The local AI service is not ready ({(int)response.StatusCode}).");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return HealthCheckResult.Unhealthy("The local AI service is not reachable.", ex);
        }
    }
}
