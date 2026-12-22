namespace DevTrack.Features.TrainingManagement.Assignments;

internal sealed class AssignmentRow
{
    public int Id { get; set; }
    public int DeveloperId { get; set; }
    public string FullName { get; set; } = "";
    public DateOnly TrainingDate { get; set; }
    public string? SubmissionText { get; set; }
    public int? Score { get; set; }
    public string? Feedback { get; set; }
}
