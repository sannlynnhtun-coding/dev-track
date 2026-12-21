using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.Health;

public sealed class GetHealthAction(ILogger<GetHealthAction> logger)
{
    public async Task<Result<HealthResponse>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        logger.LogInformation("ExecuteAsync => Health check completed.");
        return await Task.FromResult(Result<HealthResponse>.Success(new HealthResponse("healthy")));
    }
}
