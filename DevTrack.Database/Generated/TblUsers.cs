using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblUsers
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    public virtual TblRoles Role { get; set; } = null!;

    public virtual ICollection<TblAccessSessions> TblAccessSessions { get; set; } = new List<TblAccessSessions>();
}
