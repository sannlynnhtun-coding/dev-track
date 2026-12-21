using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Features.Training;
using Microsoft.Extensions.Logging.Abstractions;

namespace DevTrack.Domain.Tests;

internal static class ScreenTestFactory
{
    public static AttendanceController CreateAttendanceController(ITrainingApiClient training, IBatchApiClient batches)
    {
        return new AttendanceController(new TrainingModuleService(
            new LoadAttendancePageAction(training, batches, NullLogger<LoadAttendancePageAction>.Instance),
            new LoadScheduleAction(training, batches, NullLogger<LoadScheduleAction>.Instance),
            new LoadAttendanceFormAction(training, batches, NullLogger<LoadAttendanceFormAction>.Instance),
            new MarkAttendanceApiAction(training, NullLogger<MarkAttendanceApiAction>.Instance),
            new DownloadAttendanceAction(training, batches, NullLogger<DownloadAttendanceAction>.Instance)));
    }

    public static BatchesController CreateBatchesController(IBatchApiClient batches)
    {
        return new BatchesController(new BatchesModuleService(
            new GetBatchesApiAction(batches, NullLogger<GetBatchesApiAction>.Instance),
            new CreateBatchApiAction(batches, NullLogger<CreateBatchApiAction>.Instance),
            new LoadAssignmentsAction(batches, NullLogger<LoadAssignmentsAction>.Instance),
            new UpdateAssignmentsApiAction(batches, NullLogger<UpdateAssignmentsApiAction>.Instance)));
    }
}
