using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblPermissions
{
    public int Id { get; set; }

    public string PermissionName { get; set; } = null!;

    public virtual ICollection<TblRolePermissions> TblRolePermissions { get; set; } = new List<TblRolePermissions>();
}
