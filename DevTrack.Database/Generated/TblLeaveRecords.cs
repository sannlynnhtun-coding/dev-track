using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblLeaveRecords
{
    public int Id { get; set; }

    public int BatchId { get; set; }

    public int DeveloperId { get; set; }

    public DateOnly LeaveDate { get; set; }

    public string? Reason { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string Status { get; set; } = null!;

    public string? DecisionNote { get; set; }

    public virtual TblBatches Batch { get; set; } = null!;

    public virtual TblDevelopers Developer { get; set; } = null!;
}
