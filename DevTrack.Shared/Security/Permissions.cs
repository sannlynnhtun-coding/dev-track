namespace DevTrack.Shared.Security;

public static class Permissions
{
    public const string DashboardRead = "dashboard.read";
    public const string BatchesRead = "batches.read";
    public const string BatchesWrite = "batches.write";
    public const string DevelopersRead = "developers.read";
    public const string DevelopersWrite = "developers.write";
    public const string TrainingRead = "training.read";
    public const string TrainingWrite = "training.write";
    public const string AssignmentsRecord = "assignments.record";
    public const string AssignmentsReview = "assignments.review";
    public const string LeavesRequest = "leaves.request";
    public const string LeavesReview = "leaves.review";
    public const string AdministrationManage = "administration.manage";
    public static readonly string[] All = [DashboardRead, BatchesRead, BatchesWrite, DevelopersRead, DevelopersWrite, TrainingRead, TrainingWrite, AssignmentsRecord, AssignmentsReview, LeavesRequest, LeavesReview, AdministrationManage];
}
