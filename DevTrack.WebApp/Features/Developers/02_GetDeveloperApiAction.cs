using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Developers;

public sealed class GetDeveloperApiAction(IDeveloperApiClient api, ILogger<GetDeveloperApiAction> logger)
{
    public async Task<Result<DeveloperDetailResponse>> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetDeveloperApiAction started.");
        try
        {
            var result = await api.GetDeveloperByIdAsync(id, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => GetDeveloperApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => GetDeveloperApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetDeveloperApiAction failed.");
            return Result<DeveloperDetailResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
