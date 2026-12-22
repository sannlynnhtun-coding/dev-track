namespace DevTrack.Features.TrainingManagement.Administration;

public sealed class SaveUserRequest
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Password { get; set; }
}

public sealed class SaveRoleRequest
{
    public int Id { get; set; }
    public string RoleName { get; set; } = "";
    public List<int> PermissionIds { get; set; } = [];
}

public sealed class UserResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public int RoleId { get; set; }
    public bool IsActive { get; set; }
}

public sealed class RoleResponse
{
    public int Id { get; set; }
    public string RoleName { get; set; } = "";
    public List<int> PermissionIds { get; set; } = [];
}

public sealed class PermissionResponse
{
    public int Id { get; set; }
    public string PermissionName { get; set; } = "";
}

public sealed class AdministrationPage
{
    public List<UserResponse> Users { get; set; } = [];
    public List<RoleResponse> Roles { get; set; } = [];
    public List<PermissionResponse> Permissions { get; set; } = [];
}
