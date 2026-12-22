using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Administration;

public sealed class GetAdministrationAction(AdministrationApiClient api, ILogger<GetAdministrationAction> logger)
{
    public async Task<Result<AdministrationPage>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetAdministration started.");
        try
        {
            var result = await api.GetAdministrationAsync(cancellationToken);
            logger.LogInformation("ExecuteAsync => GetAdministration completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetAdministration failed.");
            return Result<AdministrationPage>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
