using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Developers;

public interface IDeveloperApiClient
{
    Task<PagedResult<DeveloperResponse>> GetDevelopersAsync(PaginationRequest request, CancellationToken cancellationToken = default);

    Task<Result<DeveloperDetailResponse>> GetDeveloperByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<DeveloperResponse>> CreateDeveloperAsync(DeveloperRequest request, CancellationToken cancellationToken = default);
}
