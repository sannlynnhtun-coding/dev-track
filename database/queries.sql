CREATE OR ALTER PROCEDURE dbo.GetBatches @PageNumber int, @PageSize int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM dbo.TblBatches;
    SELECT Id, BatchName, MentorName, StartDate, EndDate, TrainingMonths
    FROM dbo.TblBatches ORDER BY StartDate DESC, Id DESC
    OFFSET (CONVERT(bigint, @PageNumber) - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetDevelopers @PageNumber int, @PageSize int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM dbo.TblDevelopers;
    SELECT Id, FullName, DeveloperCode, Email, COALESCE(IsActive, 1) AS IsActive
    FROM dbo.TblDevelopers ORDER BY FullName, Id
    OFFSET (CONVERT(bigint, @PageNumber) - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetBatchDevelopers @BatchId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.Id AS DeveloperId, d.FullName, d.DeveloperCode,
        CAST(CASE WHEN bd.Id IS NULL THEN 0 ELSE 1 END AS bit) AS IsAssigned
    FROM dbo.TblDevelopers d
    LEFT JOIN dbo.TblBatchDevelopers bd ON bd.DeveloperId = d.Id AND bd.BatchId = @BatchId
    WHERE bd.Id IS NOT NULL OR (COALESCE(d.IsActive, 1) = 1
        AND NOT EXISTS (SELECT 1 FROM dbo.TblBatchDevelopers a WHERE a.DeveloperId = d.Id))
    ORDER BY d.FullName, d.Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetSchedule @BatchId int, @PageNumber int, @PageSize int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM dbo.TblTrainingCalendar WHERE BatchId = @BatchId;
    SELECT c.Id, c.BatchId, c.TrainingDate, c.DayType,
        COALESCE(c.IsAttendanceRequired, 0) AS IsAttendanceRequired,
        c.AssignmentTitle, c.AssignmentDueDate, c.Remark,
        CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.TblAttendanceRecords a
            WHERE a.BatchId = @BatchId AND a.TrainingDate = c.TrainingDate) THEN 1 ELSE 0 END AS bit) AS IsAttendanceMarked
    FROM dbo.TblTrainingCalendar c WHERE c.BatchId = @BatchId
    ORDER BY c.TrainingDate, c.Id
    OFFSET (CONVERT(bigint, @PageNumber) - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetClassDays @BatchId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TrainingDate FROM dbo.TblTrainingCalendar
    WHERE BatchId = @BatchId AND IsAttendanceRequired = 1 ORDER BY TrainingDate DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetAttendanceForm @BatchId int, @TrainingDate date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.Id AS DeveloperId, d.FullName, COALESCE(a.Status, N'Present') AS Status,
        COALESCE(a.Remark, N'') AS Remark
    FROM dbo.TblBatchDevelopers bd JOIN dbo.TblDevelopers d ON d.Id = bd.DeveloperId
    LEFT JOIN dbo.TblAttendanceRecords a ON a.BatchId = bd.BatchId AND a.DeveloperId = d.Id AND a.TrainingDate = @TrainingDate
    WHERE bd.BatchId = @BatchId ORDER BY d.FullName, d.Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetAttendanceSummary @BatchId int, @PageNumber int = 1, @PageSize int = 2147483647
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Classes int = (SELECT COUNT(*) FROM dbo.TblTrainingCalendar WHERE BatchId = @BatchId AND IsAttendanceRequired = 1);
    DECLARE @Minimum int = COALESCE((SELECT MinAttendancePercent FROM dbo.TblBatches WHERE Id = @BatchId), 80);
    SELECT COUNT(*) FROM dbo.TblBatchDevelopers WHERE BatchId = @BatchId;
    WITH Counts AS (
        SELECT d.Id AS DeveloperId, d.FullName, d.DeveloperCode,
            SUM(CASE WHEN a.Status = N'Present' THEN 1 ELSE 0 END) AS PresentDays,
            SUM(CASE WHEN a.Status = N'Absent' THEN 1 ELSE 0 END) AS AbsentDays,
            SUM(CASE WHEN a.Status = N'Leave' THEN 1 ELSE 0 END) AS LeaveDays
        FROM dbo.TblBatchDevelopers bd JOIN dbo.TblDevelopers d ON d.Id = bd.DeveloperId
        LEFT JOIN dbo.TblAttendanceRecords a ON a.BatchId = bd.BatchId AND a.DeveloperId = d.Id
        WHERE bd.BatchId = @BatchId GROUP BY d.Id, d.FullName, d.DeveloperCode
    )
    SELECT DeveloperId, FullName, DeveloperCode, @Classes AS TotalClasses, PresentDays, AbsentDays, LeaveDays,
        @Minimum AS MinAttendancePercent
    FROM Counts ORDER BY FullName, DeveloperId
    OFFSET (CONVERT(bigint, @PageNumber) - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetDeveloperDetails @DeveloperId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FullName, DeveloperCode, Email, Phone, COALESCE(IsActive, 1) AS IsActive, CreatedAt
    FROM dbo.TblDevelopers WHERE Id = @DeveloperId;
    DECLARE @BatchId int = (SELECT TOP (1) b.Id FROM dbo.TblBatchDevelopers bd
        JOIN dbo.TblBatches b ON b.Id = bd.BatchId WHERE bd.DeveloperId = @DeveloperId ORDER BY b.StartDate DESC, b.Id DESC);
    SELECT Id AS BatchId, BatchName, MentorName, StartDate, EndDate, MinAttendancePercent FROM dbo.TblBatches WHERE Id = @BatchId;
    SELECT (SELECT COUNT(*) FROM dbo.TblTrainingCalendar WHERE BatchId = @BatchId AND IsAttendanceRequired = 1) AS TotalClasses,
        COUNT(CASE WHEN Status = N'Present' THEN 1 END) AS PresentDays,
        COUNT(CASE WHEN Status = N'Absent' THEN 1 END) AS AbsentDays,
        COUNT(CASE WHEN Status = N'Leave' THEN 1 END) AS LeaveDays,
        COUNT(CASE WHEN Status = N'Late' THEN 1 END) AS LateDays
    FROM dbo.TblAttendanceRecords WHERE BatchId = @BatchId AND DeveloperId = @DeveloperId;
    SELECT TOP (10) Status, TrainingDate, Remark FROM dbo.TblAttendanceRecords
    WHERE BatchId = @BatchId AND DeveloperId = @DeveloperId ORDER BY TrainingDate DESC, Id DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetDashboardReport @RecentOnly bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (CASE WHEN @RecentOnly = 1 THEN 5 ELSE 2147483647 END)
        b.Id, b.BatchName, COALESCE(b.MentorName, N'Unassigned') AS MentorName,
        (SELECT COUNT(*) FROM dbo.TblBatchDevelopers bd WHERE bd.BatchId = b.Id) AS DeveloperCount,
        CAST(0 AS decimal(18,2)) AS AverageAttendance
    FROM dbo.TblBatches b ORDER BY b.CreatedAt DESC, b.Id DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetDashboard @Today date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT (SELECT COUNT(*) FROM dbo.TblBatches) AS TotalBatches,
        (SELECT COUNT(*) FROM dbo.TblDevelopers) AS TotalDevelopers,
        (SELECT COUNT(*) FROM dbo.TblBatches WHERE StartDate <= @Today AND EndDate >= @Today) AS ActiveBatches,
        COALESCE((SELECT SUM(CASE WHEN Status = N'Present' THEN 1.0 ELSE 0 END) * 100 / NULLIF(COUNT(*), 0)
            FROM dbo.TblAttendanceRecords), 0) AS OverallAttendanceRate;
    EXEC dbo.GetDashboardReport @RecentOnly = 1;
    SELECT FORMAT(TrainingDate, 'MM/dd') AS Date, PresentCount FROM (
        SELECT TOP (7) TrainingDate, SUM(CASE WHEN Status = N'Present' THEN 1 ELSE 0 END) AS PresentCount
        FROM dbo.TblAttendanceRecords GROUP BY TrainingDate ORDER BY TrainingDate DESC
    ) trend ORDER BY TrainingDate;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetUserPermissions @UserId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.PermissionName FROM dbo.TblUsers u
    JOIN dbo.TblRolePermissions rp ON rp.RoleId = u.RoleId
    JOIN dbo.TblPermissions p ON p.Id = rp.PermissionId
    WHERE u.Id = @UserId AND u.IsActive = 1 ORDER BY p.PermissionName;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetMe @UserId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Id AS UserId, u.Username, u.DisplayName, r.RoleName AS Role
    FROM dbo.TblUsers u JOIN dbo.TblRoles r ON r.Id = u.RoleId WHERE u.Id = @UserId AND u.IsActive = 1;
    EXEC dbo.GetUserPermissions @UserId;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetSessionUser @TokenHash varchar(64), @Now datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.UserId FROM dbo.TblAccessSessions s JOIN dbo.TblUsers u ON u.Id = s.UserId
    WHERE s.TokenHash = @TokenHash AND s.IsRevoked = 0 AND s.ExpiresAtUtc > @Now AND u.IsActive = 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.CheckAttendanceDate @BatchId int, @TrainingDate date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COALESCE(MAX(CASE WHEN IsAttendanceRequired = 1 THEN 2 ELSE 1 END), 0) FROM dbo.TblTrainingCalendar WHERE BatchId = @BatchId AND TrainingDate = @TrainingDate;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MarkAttendance @BatchId int, @TrainingDate date, @Markings nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.TblTrainingCalendar WITH (UPDLOCK, HOLDLOCK)
            WHERE BatchId = @BatchId AND TrainingDate = @TrainingDate)
        BEGIN
            ROLLBACK;
            SELECT N'Date not found in calendar.';
            RETURN;
        END;
        IF NOT EXISTS (SELECT 1 FROM dbo.TblTrainingCalendar WHERE BatchId = @BatchId
            AND TrainingDate = @TrainingDate AND IsAttendanceRequired = 1)
        BEGIN
            ROLLBACK;
            SELECT N'Attendance can only be marked on class days.';
            RETURN;
        END;
        DECLARE @Submitted TABLE (DeveloperId int, Status nvarchar(50), Remark nvarchar(500));
        INSERT INTO @Submitted SELECT DeveloperId, Status, Remark FROM OPENJSON(@Markings)
            WITH (DeveloperId int, Status nvarchar(50), Remark nvarchar(500));
        IF EXISTS (SELECT DeveloperId FROM @Submitted GROUP BY DeveloperId HAVING COUNT(*) > 1)
            OR EXISTS (SELECT DeveloperId FROM @Submitted EXCEPT SELECT DeveloperId FROM dbo.TblBatchDevelopers WITH (UPDLOCK, HOLDLOCK) WHERE BatchId = @BatchId)
            OR EXISTS (SELECT DeveloperId FROM dbo.TblBatchDevelopers WHERE BatchId = @BatchId EXCEPT SELECT DeveloperId FROM @Submitted)
        BEGIN
            ROLLBACK;
            SELECT N'Submit exactly one mark for each developer assigned to the batch.';
            RETURN;
        END;
        DELETE a FROM dbo.TblAttendanceRecords a
            WHERE a.BatchId = @BatchId AND a.TrainingDate = @TrainingDate
                AND NOT EXISTS (SELECT 1 FROM @Submitted s WHERE s.DeveloperId = a.DeveloperId);
        UPDATE a SET Status = s.Status, Remark = s.Remark FROM dbo.TblAttendanceRecords a
            JOIN @Submitted s ON s.DeveloperId = a.DeveloperId
            WHERE a.BatchId = @BatchId AND a.TrainingDate = @TrainingDate;
        INSERT INTO dbo.TblAttendanceRecords (BatchId, DeveloperId, TrainingDate, Status, Remark)
            SELECT @BatchId, s.DeveloperId, @TrainingDate, s.Status, s.Remark FROM @Submitted s
            WHERE NOT EXISTS (SELECT 1 FROM dbo.TblAttendanceRecords a
                WHERE a.BatchId = @BatchId AND a.TrainingDate = @TrainingDate AND a.DeveloperId = s.DeveloperId);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.UpdateAssignments @BatchId int, @DeveloperIds nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        -- Serialize roster replacement with attendance's class and roster checks.
        DECLARE @CalendarCount int;
        SELECT @CalendarCount = COUNT(*) FROM dbo.TblTrainingCalendar WITH (UPDLOCK, HOLDLOCK) WHERE BatchId = @BatchId;
        IF NOT EXISTS (SELECT 1 FROM dbo.TblBatches WHERE Id = @BatchId)
        BEGIN
            ROLLBACK;
            SELECT N'Batch not found.';
            RETURN;
        END;
        DECLARE @Selected TABLE (DeveloperId int);
        INSERT INTO @Selected SELECT CONVERT(int, value) FROM OPENJSON(@DeveloperIds);
        IF EXISTS (SELECT DeveloperId FROM @Selected GROUP BY DeveloperId HAVING COUNT(*) > 1)
            OR EXISTS (SELECT DeveloperId FROM @Selected EXCEPT SELECT Id FROM dbo.TblDevelopers)
        BEGIN
            ROLLBACK;
            SELECT N'Choose distinct, existing developers.';
            RETURN;
        END;
        DELETE FROM dbo.TblBatchDevelopers WHERE BatchId = @BatchId;
        INSERT INTO dbo.TblBatchDevelopers (BatchId, DeveloperId)
            SELECT @BatchId, DeveloperId FROM @Selected;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO
