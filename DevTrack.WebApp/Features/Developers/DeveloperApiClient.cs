using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Developers;

public class DeveloperApiClient : ApiClientBase, IDeveloperApiClient
{
    public DeveloperApiClient(IHttpClientFactory httpClientFactory, ILogger<DeveloperApiClient> logger)
        : base(httpClientFactory, logger)
    {
    }

    public async Task<PagedResult<DeveloperResponse>> GetDevelopersAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await GetAsync<PagedResult<DeveloperResponse>>(WithPagination("/api/developers", request), PagedResult<DeveloperResponse>.Failure, cancellationToken);
    }

    public async Task<Result<DeveloperDetailResponse>> GetDeveloperByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<DeveloperDetailResponse>>($"/api/developers/{id}", Result<DeveloperDetailResponse>.Failure, cancellationToken);
    }

    public async Task<Result<DeveloperResponse>> CreateDeveloperAsync(DeveloperRequest request, CancellationToken cancellationToken = default)
    {
        return await PostAsync<DeveloperRequest, Result<DeveloperResponse>>("/api/developers", request, Result<DeveloperResponse>.Failure, cancellationToken);
    }
}
