using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Developers;

/// <summary>
/// Developers workflow:
/// 1. GetDevelopers
/// 2. GetDeveloperById
/// 3. CreateDeveloper
/// </summary>
public sealed class DevelopersModuleService(
    GetDevelopersApiAction getDevelopers,
    GetDeveloperApiAction getDeveloper,
    CreateDeveloperApiAction createDeveloper)
{
    public async Task<PagedResult<DeveloperResponse>> GetDevelopersAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        return await getDevelopers.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<DeveloperDetailResponse>> GetDeveloperByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await getDeveloper.ExecuteAsync(id, cancellationToken);
    }

    public async Task<Result<DeveloperResponse>> CreateDeveloperAsync(
        DeveloperRequest request,
        CancellationToken cancellationToken = default)
    {
        return await createDeveloper.ExecuteAsync(request, cancellationToken);
    }
}
