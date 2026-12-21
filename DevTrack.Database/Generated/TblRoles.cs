using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblRoles
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<TblRolePermissions> TblRolePermissions { get; set; } = new List<TblRolePermissions>();

    public virtual ICollection<TblUsers> TblUsers { get; set; } = new List<TblUsers>();
}
