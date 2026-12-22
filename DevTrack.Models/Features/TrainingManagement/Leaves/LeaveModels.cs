using DevTrack.Features.TrainingManagement.Training;

namespace DevTrack.Features.TrainingManagement.Leaves;

public sealed class LeaveRequest
{
    public int BatchId { get; set; }
    public int DeveloperId { get; set; }
    public DateOnly LeaveDate { get; set; }
    public string Reason { get; set; } = "";
}

public sealed class LeaveReviewRequest
{
    public int Id { get; set; }
    public bool Approve { get; set; }
    public string? DecisionNote { get; set; }
}

public sealed class LeaveResponse
{
    public int Id { get; set; }
    public int DeveloperId { get; set; }
    public string FullName { get; set; } = "";
    public DateOnly LeaveDate { get; set; }
    public string? Reason { get; set; }
    public string Status { get; set; } = "Pending";
    public string? ApprovedBy { get; set; }
    public string? DecisionNote { get; set; }
}

public sealed class LeavePage
{
    public int BatchId { get; set; }
    public List<LeaveResponse> Items { get; set; } = [];
    public List<DeveloperOption> Developers { get; set; } = [];
    public List<TrainingDateOption> Dates { get; set; } = [];
}
