using DevTrack.Features.TrainingManagement.Training;

namespace DevTrack.Features.TrainingManagement.Assignments;

public sealed class AssignmentRequest
{
    public int BatchId { get; set; }
    public int DeveloperId { get; set; }
    public DateOnly TrainingDate { get; set; }
    public string SubmissionText { get; set; } = "";
}

public sealed class AssignmentReviewRequest
{
    public int Id { get; set; }
    public int Score { get; set; }
    public string? Feedback { get; set; }
}

public sealed class AssignmentResponse
{
    public int Id { get; set; }
    public int DeveloperId { get; set; }
    public string FullName { get; set; } = "";
    public DateOnly TrainingDate { get; set; }
    public string? SubmissionText { get; set; }
    public int? Score { get; set; }
    public string? Feedback { get; set; }
}

public sealed class AssignmentPage
{
    public int BatchId { get; set; }
    public List<AssignmentResponse> Items { get; set; } = [];
    public List<DeveloperOption> Developers { get; set; } = [];
    public List<TrainingDateOption> Dates { get; set; } = [];
}
