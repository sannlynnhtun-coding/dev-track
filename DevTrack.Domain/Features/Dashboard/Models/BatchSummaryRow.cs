namespace DevTrack.Features.TrainingManagement.Dashboard;

internal sealed class BatchSummaryRow
{
    public int Id { get; set; }
    public string BatchName { get; set; } = string.Empty;
    public string MentorName { get; set; } = string.Empty;
    public int DeveloperCount { get; set; }
    public decimal AverageAttendance { get; set; }
    public BatchSummaryModel ToResponse()
    {
        return new BatchSummaryModel
        {
            Id = this.Id,
            BatchName = this.BatchName,
            MentorName = this.MentorName,
            DeveloperCount = this.DeveloperCount,
            AverageAttendance = this.AverageAttendance
        };
    }
}
