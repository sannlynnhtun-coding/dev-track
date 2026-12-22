using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Administration;

public sealed class AdministrationApiClient(IHttpClientFactory factory, ILogger<AdministrationApiClient> logger)
    : ApiClientBase(factory, logger)
{
    public async Task<Result<AdministrationPage>> GetAdministrationAsync(CancellationToken cancellationToken)
    {
        return await GetAsync<Result<AdministrationPage>>("/api/administration", Result<AdministrationPage>.Failure, cancellationToken);
    }

    public async Task<Result> SaveUserAsync(SaveUserRequest request, CancellationToken cancellationToken)
    {
        return await PostAsync<SaveUserRequest, Result>("/api/administration/users", request, Result.Failure, cancellationToken);
    }

    public async Task<Result> SaveRoleAsync(SaveRoleRequest request, CancellationToken cancellationToken)
    {
        return await PostAsync<SaveRoleRequest, Result>("/api/administration/roles", request, Result.Failure, cancellationToken);
    }
}
