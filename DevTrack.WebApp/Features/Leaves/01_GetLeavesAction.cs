using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Leaves;

public sealed class GetLeavesAction(LeavesApiClient api, ILogger<GetLeavesAction> logger)
{
    public async Task<Result<LeavePage>> ExecuteAsync(int batchId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetLeaves started.");
        try
        {
            var result = await api.GetLeavesAsync(batchId, cancellationToken);
            logger.LogInformation("ExecuteAsync => GetLeaves completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetLeaves failed.");
            return Result<LeavePage>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
