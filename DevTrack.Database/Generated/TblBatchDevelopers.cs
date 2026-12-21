using System;
using System.Collections.Generic;

namespace DevTrack.Database.Entities;

public partial class TblBatchDevelopers
{
    public int Id { get; set; }

    public int BatchId { get; set; }

    public int DeveloperId { get; set; }

    public virtual TblBatches Batch { get; set; } = null!;

    public virtual TblDevelopers Developer { get; set; } = null!;
}
