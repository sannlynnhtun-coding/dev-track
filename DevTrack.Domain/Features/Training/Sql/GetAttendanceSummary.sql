SELECT COUNT(*) FROM TblBatchDevelopers WHERE BatchId = @BatchId;
WITH Counts AS (
    SELECT d.Id AS DeveloperId, d.FullName, d.DeveloperCode,
        SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) AS PresentDays,
        SUM(CASE WHEN a.Status = 'Absent' THEN 1 ELSE 0 END) AS AbsentDays,
        SUM(CASE WHEN a.Status = 'Leave' THEN 1 ELSE 0 END) AS LeaveDays
    FROM TblBatchDevelopers bd JOIN TblDevelopers d ON d.Id = bd.DeveloperId
    LEFT JOIN TblAttendanceRecords a ON a.BatchId = bd.BatchId AND a.DeveloperId = d.Id
    WHERE bd.BatchId = @BatchId GROUP BY d.Id, d.FullName, d.DeveloperCode
)
SELECT DeveloperId, FullName, DeveloperCode, (SELECT COUNT(*) FROM TblTrainingCalendar WHERE BatchId = @BatchId AND IsAttendanceRequired = 1) AS TotalClasses, PresentDays, AbsentDays, LeaveDays,
    COALESCE((SELECT MinAttendancePercent FROM TblBatches WHERE Id = @BatchId), 80) AS MinAttendancePercent
FROM Counts ORDER BY FullName, DeveloperId
LIMIT @PageSize OFFSET (CAST(@PageNumber AS INTEGER) - 1) * @PageSize;
