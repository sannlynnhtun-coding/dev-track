using DevTrack.Features.TrainingManagement.Dashboard;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Dashboard;

public sealed class GetDashboardApiAction(IDashboardApiClient api, ILogger<GetDashboardApiAction> logger)
{
    public async Task<Result<DashboardResponse>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetDashboardApiAction started.");
        try
        {
            var result = await api.GetDashboardDataAsync(cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => GetDashboardApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => GetDashboardApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetDashboardApiAction failed.");
            return Result<DashboardResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
