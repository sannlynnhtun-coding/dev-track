using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Administration;

public sealed class SaveRoleAction(AdministrationApiClient api, ILogger<SaveRoleAction> logger)
{
    public async Task<Result> ExecuteAsync(SaveRoleRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => SaveRole started.");
        try
        {
            var result = await api.SaveRoleAsync(request, cancellationToken);
            logger.LogInformation("ExecuteAsync => SaveRole completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => SaveRole failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
