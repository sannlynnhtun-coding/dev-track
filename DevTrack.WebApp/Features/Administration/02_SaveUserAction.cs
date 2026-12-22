using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Administration;

public sealed class SaveUserAction(AdministrationApiClient api, ILogger<SaveUserAction> logger)
{
    public async Task<Result> ExecuteAsync(SaveUserRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => SaveUser started.");
        try
        {
            var result = await api.SaveUserAsync(request, cancellationToken);
            logger.LogInformation("ExecuteAsync => SaveUser completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => SaveUser failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
