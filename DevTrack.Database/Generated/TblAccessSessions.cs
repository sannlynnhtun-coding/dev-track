using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblAccessSessions
{
    public string TokenHash { get; set; } = null!;

    public int UserId { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public bool IsRevoked { get; set; }

    public virtual TblUsers User { get; set; } = null!;
}
