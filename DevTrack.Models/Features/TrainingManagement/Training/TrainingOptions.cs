namespace DevTrack.Features.TrainingManagement.Training;

public sealed class DeveloperOption
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
}

public sealed class TrainingDateOption
{
    public DateOnly TrainingDate { get; set; }
    public string Title { get; set; } = "";
}
