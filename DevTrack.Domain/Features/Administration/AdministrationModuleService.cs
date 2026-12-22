using DevTrack.Shared;
using DevTrack.Features.TrainingManagement.Administration;

namespace DevTrack.Features.TrainingManagement.Administration;

/// <summary>
/// Administration workflow:
/// 1. GetAdministration
/// 2. SaveUser
/// 3. SaveRole
/// </summary>
public sealed class AdministrationModuleService(
    GetAdministrationAction getAdministration,
    SaveUserAction saveUser,
    SaveRoleAction saveRole)
{
    public async Task<Result<AdministrationPage>> GetAdministrationAsync(CancellationToken cancellationToken = default)
    {
        return await getAdministration.ExecuteAsync(cancellationToken);
    }

    public async Task<Result> SaveUserAsync(SaveUserRequest request, int actorId, CancellationToken cancellationToken = default)
    {
        return await saveUser.ExecuteAsync(request, actorId, cancellationToken);
    }

    public async Task<Result> SaveRoleAsync(SaveRoleRequest request, int actorId, CancellationToken cancellationToken = default)
    {
        return await saveRole.ExecuteAsync(request, actorId, cancellationToken);
    }
}
