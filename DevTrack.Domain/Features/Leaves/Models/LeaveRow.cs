namespace DevTrack.Features.TrainingManagement.Leaves;

internal sealed class LeaveRow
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
