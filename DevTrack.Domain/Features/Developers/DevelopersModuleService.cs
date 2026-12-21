using DevTrack.Domain.Shared.Attendance;
using DevTrack.Shared;

namespace DevTrack.Features.TrainingManagement.Developers;

/// <summary>
/// Developers workflow:
/// 1. GetDevelopers
/// 2. CreateDeveloper
/// 3. GetDeveloper
/// </summary>
public sealed class DevelopersModuleService(
    GetDevelopersAction getDevelopers,
    CreateDeveloperAction createDeveloper,
    GetDeveloperAction getDeveloper)
{
    public async Task<PagedResult<DeveloperResponse>> GetDevelopersAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        return await getDevelopers.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<DeveloperResponse>> CreateDeveloperAsync(
        DeveloperRequest request,
        CancellationToken cancellationToken = default)
    {
        return await createDeveloper.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<DeveloperDetailResponse>> GetDeveloperAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await getDeveloper.ExecuteAsync(id, cancellationToken);
    }
}
