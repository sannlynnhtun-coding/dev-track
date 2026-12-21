using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Developers;

public sealed class CreateDeveloperApiAction(IDeveloperApiClient api, ILogger<CreateDeveloperApiAction> logger)
{
    public async Task<Result<DeveloperResponse>> ExecuteAsync(DeveloperRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => CreateDeveloperApiAction started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => Invalid request.");
                return Result<DeveloperResponse>.Failure("A request is required.");
            }

            var result = await api.CreateDeveloperAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => CreateDeveloperApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => CreateDeveloperApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => CreateDeveloperApiAction failed.");
            return Result<DeveloperResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
