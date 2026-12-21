using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblDevelopers
{
    public int Id { get; set; }

    public string? DeveloperCode { get; set; }

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<TblAssignmentSubmissions> TblAssignmentSubmissions { get; set; } = new List<TblAssignmentSubmissions>();

    public virtual ICollection<TblAttendanceRecords> TblAttendanceRecords { get; set; } = new List<TblAttendanceRecords>();

    public virtual ICollection<TblBatchDevelopers> TblBatchDevelopers { get; set; } = new List<TblBatchDevelopers>();

    public virtual ICollection<TblLeaveRecords> TblLeaveRecords { get; set; } = new List<TblLeaveRecords>();
}
