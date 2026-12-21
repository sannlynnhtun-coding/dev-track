using DevTrack.Shared;

namespace DevTrack.Features.Health;

/// <summary>
/// Health workflow:
/// 1. GetHealth
/// </summary>
public sealed class HealthModuleService(
    GetHealthAction getHealth)
{
    public async Task<Result<HealthResponse>> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        return await getHealth.ExecuteAsync(cancellationToken);
    }
}
