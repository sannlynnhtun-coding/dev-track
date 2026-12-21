using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblAttendanceRecords
{
    public int Id { get; set; }

    public int BatchId { get; set; }

    public int DeveloperId { get; set; }

    public DateOnly TrainingDate { get; set; }

    public string Status { get; set; } = null!;

    public string? Remark { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblBatches Batch { get; set; } = null!;

    public virtual TblDevelopers Developer { get; set; } = null!;
}
