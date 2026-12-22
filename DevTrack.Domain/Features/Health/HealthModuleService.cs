using DevTrack.Shared;

namespace DevTrack.Features.Health;

/// <summary>
/// Health workflow:
/// 1. GetHealth
/// 2. CheckReadiness
/// </summary>
public sealed class HealthModuleService(
    GetHealthAction getHealth,
    CheckReadinessAction checkReadiness)
{
    public async Task<Result<HealthResponse>> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        return await getHealth.ExecuteAsync(cancellationToken);
    }
    public async Task<Result<HealthResponse>> CheckReadinessAsync(CancellationToken cancellationToken = default)
    {
        return await checkReadiness.ExecuteAsync(cancellationToken);
    }
}
