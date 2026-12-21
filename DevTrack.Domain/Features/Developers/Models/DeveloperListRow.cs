namespace DevTrack.Features.TrainingManagement.Developers;

internal sealed class DeveloperListRow
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? DeveloperCode { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}
