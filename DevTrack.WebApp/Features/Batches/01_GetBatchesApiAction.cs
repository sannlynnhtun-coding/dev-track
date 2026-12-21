using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Batches;

public sealed class GetBatchesApiAction(IBatchApiClient api, ILogger<GetBatchesApiAction> logger)
{
    public async Task<PagedResult<BatchResponse>> ExecuteAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetBatchesApiAction started.");
        try
        {
            if (request is null || request.PageNumber < 1 || request.PageSize < 1 || request.PageSize > PaginationRequest.MaximumPageSize)
            {
                logger.LogWarning("ExecuteAsync => Invalid request.");
                return PagedResult<BatchResponse>.Failure("Choose valid pagination.");
            }

            var result = await api.GetBatchesAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => GetBatchesApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => GetBatchesApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetBatchesApiAction failed.");
            return PagedResult<BatchResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
