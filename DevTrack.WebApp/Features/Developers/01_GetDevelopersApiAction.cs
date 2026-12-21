using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Developers;

public sealed class GetDevelopersApiAction(IDeveloperApiClient api, ILogger<GetDevelopersApiAction> logger)
{
    public async Task<PagedResult<DeveloperResponse>> ExecuteAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetDevelopersApiAction started.");
        try
        {
            if (request is null || request.PageNumber < 1 || request.PageSize < 1 || request.PageSize > PaginationRequest.MaximumPageSize)
            {
                logger.LogWarning("ExecuteAsync => Invalid request.");
                return PagedResult<DeveloperResponse>.Failure("Choose valid pagination.");
            }

            var result = await api.GetDevelopersAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => GetDevelopersApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => GetDevelopersApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetDevelopersApiAction failed.");
            return PagedResult<DeveloperResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
