using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblRolePermissions
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }

    public int Id { get; set; }

    public virtual TblPermissions Permission { get; set; } = null!;

    public virtual TblRoles Role { get; set; } = null!;
}
