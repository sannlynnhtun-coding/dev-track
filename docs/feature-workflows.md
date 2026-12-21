# Feature workflow index

Open the module first to see the feature flow. Module methods only await their corresponding numbered action, preserving cancellation. API controllers use the Domain module for their feature; MVC controllers use their screen module. Shared HTTP transport supports actions, and feature row/view/helper models live in Models/.

## DevTrack.Domain / Auth

Front door: [AuthModuleService.cs](../DevTrack.Domain/Features/Auth/AuthModuleService.cs)

- [01_LoginAction.cs](../DevTrack.Domain/Features/Auth/01_LoginAction.cs)
- [02_GetMeAction.cs](../DevTrack.Domain/Features/Auth/02_GetMeAction.cs)
- [03_GetPermissionsAction.cs](../DevTrack.Domain/Features/Auth/03_GetPermissionsAction.cs)
- [04_CheckPermissionsAction.cs](../DevTrack.Domain/Features/Auth/04_CheckPermissionsAction.cs)
- [05_LogoutAction.cs](../DevTrack.Domain/Features/Auth/05_LogoutAction.cs)

## DevTrack.Domain / Batches

Front door: [BatchesModuleService.cs](../DevTrack.Domain/Features/Batches/BatchesModuleService.cs)

- [01_GetBatchesAction.cs](../DevTrack.Domain/Features/Batches/01_GetBatchesAction.cs)
- [02_CreateBatchAction.cs](../DevTrack.Domain/Features/Batches/02_CreateBatchAction.cs)
- [03_GetBatchAction.cs](../DevTrack.Domain/Features/Batches/03_GetBatchAction.cs)
- [04_GetBatchDevelopersAction.cs](../DevTrack.Domain/Features/Batches/04_GetBatchDevelopersAction.cs)
- [05_UpdateAssignmentsAction.cs](../DevTrack.Domain/Features/Batches/05_UpdateAssignmentsAction.cs)

## DevTrack.Domain / Dashboard

Front door: [DashboardModuleService.cs](../DevTrack.Domain/Features/Dashboard/DashboardModuleService.cs)

- [01_GetDashboardAction.cs](../DevTrack.Domain/Features/Dashboard/01_GetDashboardAction.cs)
- [02_GetDashboardReportAction.cs](../DevTrack.Domain/Features/Dashboard/02_GetDashboardReportAction.cs)

## DevTrack.Domain / Developers

Front door: [DevelopersModuleService.cs](../DevTrack.Domain/Features/Developers/DevelopersModuleService.cs)

- [01_GetDevelopersAction.cs](../DevTrack.Domain/Features/Developers/01_GetDevelopersAction.cs)
- [02_CreateDeveloperAction.cs](../DevTrack.Domain/Features/Developers/02_CreateDeveloperAction.cs)
- [03_GetDeveloperAction.cs](../DevTrack.Domain/Features/Developers/03_GetDeveloperAction.cs)

## DevTrack.Domain / Health

Front door: [HealthModuleService.cs](../DevTrack.Domain/Features/Health/HealthModuleService.cs)

- [01_GetHealthAction.cs](../DevTrack.Domain/Features/Health/01_GetHealthAction.cs)

## DevTrack.Domain / Training

Front door: [TrainingModuleService.cs](../DevTrack.Domain/Features/Training/TrainingModuleService.cs)

- [01_GetScheduleAction.cs](../DevTrack.Domain/Features/Training/01_GetScheduleAction.cs)
- [02_GetClassDaysAction.cs](../DevTrack.Domain/Features/Training/02_GetClassDaysAction.cs)
- [03_GetAttendanceFormAction.cs](../DevTrack.Domain/Features/Training/03_GetAttendanceFormAction.cs)
- [04_MarkAttendanceAction.cs](../DevTrack.Domain/Features/Training/04_MarkAttendanceAction.cs)
- [05_GetAttendanceSummaryAction.cs](../DevTrack.Domain/Features/Training/05_GetAttendanceSummaryAction.cs)
- [06_GetFullAttendanceSummaryAction.cs](../DevTrack.Domain/Features/Training/06_GetFullAttendanceSummaryAction.cs)

## DevTrack.WebApp / Auth

Front door: [AuthModuleService.cs](../DevTrack.WebApp/Features/Auth/AuthModuleService.cs)

- [01_LoginApiAction.cs](../DevTrack.WebApp/Features/Auth/01_LoginApiAction.cs)
- [02_MeApiAction.cs](../DevTrack.WebApp/Features/Auth/02_MeApiAction.cs)
- [03_LogoutApiAction.cs](../DevTrack.WebApp/Features/Auth/03_LogoutApiAction.cs)

## DevTrack.WebApp / Batches

Front door: [BatchesModuleService.cs](../DevTrack.WebApp/Features/Batches/BatchesModuleService.cs)

- [01_GetBatchesApiAction.cs](../DevTrack.WebApp/Features/Batches/01_GetBatchesApiAction.cs)
- [02_CreateBatchApiAction.cs](../DevTrack.WebApp/Features/Batches/02_CreateBatchApiAction.cs)
- [03_LoadAssignmentsAction.cs](../DevTrack.WebApp/Features/Batches/03_LoadAssignmentsAction.cs)
- [04_UpdateAssignmentsApiAction.cs](../DevTrack.WebApp/Features/Batches/04_UpdateAssignmentsApiAction.cs)

## DevTrack.WebApp / Dashboard

Front door: [DashboardModuleService.cs](../DevTrack.WebApp/Features/Dashboard/DashboardModuleService.cs)

- [01_GetDashboardApiAction.cs](../DevTrack.WebApp/Features/Dashboard/01_GetDashboardApiAction.cs)
- [02_DownloadDashboardAction.cs](../DevTrack.WebApp/Features/Dashboard/02_DownloadDashboardAction.cs)

## DevTrack.WebApp / Developers

Front door: [DevelopersModuleService.cs](../DevTrack.WebApp/Features/Developers/DevelopersModuleService.cs)

- [01_GetDevelopersApiAction.cs](../DevTrack.WebApp/Features/Developers/01_GetDevelopersApiAction.cs)
- [02_GetDeveloperApiAction.cs](../DevTrack.WebApp/Features/Developers/02_GetDeveloperApiAction.cs)
- [03_CreateDeveloperApiAction.cs](../DevTrack.WebApp/Features/Developers/03_CreateDeveloperApiAction.cs)

## DevTrack.WebApp / Training

Front door: [TrainingModuleService.cs](../DevTrack.WebApp/Features/Training/TrainingModuleService.cs)

- [01_LoadAttendancePageAction.cs](../DevTrack.WebApp/Features/Training/01_LoadAttendancePageAction.cs)
- [02_LoadScheduleAction.cs](../DevTrack.WebApp/Features/Training/02_LoadScheduleAction.cs)
- [03_LoadAttendanceFormAction.cs](../DevTrack.WebApp/Features/Training/03_LoadAttendanceFormAction.cs)
- [04_MarkAttendanceApiAction.cs](../DevTrack.WebApp/Features/Training/04_MarkAttendanceApiAction.cs)
- [05_DownloadAttendanceAction.cs](../DevTrack.WebApp/Features/Training/05_DownloadAttendanceAction.cs)
