namespace DevTrack.Features.TrainingManagement.Calendar;

public sealed class CalendarDayRequest
{
    public int Id { get; set; }
    public string DayType { get; set; } = "Class Day";
    public string? AssignmentTitle { get; set; }
    public DateOnly? AssignmentDueDate { get; set; }
    public string? Remark { get; set; }
}

public sealed class CalendarDayResponse
{
    public int Id { get; set; }
    public int BatchId { get; set; }
    public DateOnly TrainingDate { get; set; }
    public string DayType { get; set; } = "";
    public string? AssignmentTitle { get; set; }
    public DateOnly? AssignmentDueDate { get; set; }
    public string? Remark { get; set; }
}
