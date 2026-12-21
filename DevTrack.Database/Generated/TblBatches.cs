using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblBatches
{
    public int Id { get; set; }

    public string BatchName { get; set; } = null!;

    public string? MentorName { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int? TrainingMonths { get; set; }

    public int? DaysPerWeek { get; set; }

    public int? MinAttendancePercent { get; set; }

    public int? MonthlyLeaveAllowed { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<TblAssignmentSubmissions> TblAssignmentSubmissions { get; set; } = new List<TblAssignmentSubmissions>();

    public virtual ICollection<TblAttendanceRecords> TblAttendanceRecords { get; set; } = new List<TblAttendanceRecords>();

    public virtual ICollection<TblBatchDevelopers> TblBatchDevelopers { get; set; } = new List<TblBatchDevelopers>();

    public virtual ICollection<TblLeaveRecords> TblLeaveRecords { get; set; } = new List<TblLeaveRecords>();

    public virtual ICollection<TblTrainingCalendar> TblTrainingCalendar { get; set; } = new List<TblTrainingCalendar>();
}
