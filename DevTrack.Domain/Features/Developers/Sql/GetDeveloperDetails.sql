SELECT Id, FullName, DeveloperCode, Email, Phone, COALESCE(IsActive, 1) AS IsActive, CreatedAt
FROM TblDevelopers WHERE Id = @DeveloperId;

SELECT b.Id AS BatchId, b.BatchName, b.MentorName, b.StartDate, b.EndDate, b.MinAttendancePercent
FROM TblBatchDevelopers bd JOIN TblBatches b ON b.Id = bd.BatchId
WHERE bd.DeveloperId = @DeveloperId
ORDER BY b.StartDate DESC, b.Id DESC LIMIT 1;

WITH CurrentBatch AS (
    SELECT b.Id FROM TblBatchDevelopers bd JOIN TblBatches b ON b.Id = bd.BatchId
    WHERE bd.DeveloperId = @DeveloperId ORDER BY b.StartDate DESC, b.Id DESC LIMIT 1
)
SELECT (SELECT COUNT(*) FROM TblTrainingCalendar
        WHERE BatchId = (SELECT Id FROM CurrentBatch) AND IsAttendanceRequired = 1) AS TotalClasses,
    COUNT(CASE WHEN Status = 'Present' THEN 1 END) AS PresentDays,
    COUNT(CASE WHEN Status = 'Absent' THEN 1 END) AS AbsentDays,
    COUNT(CASE WHEN Status = 'Leave' THEN 1 END) AS LeaveDays,
    COUNT(CASE WHEN Status = 'Late' THEN 1 END) AS LateDays
FROM TblAttendanceRecords
WHERE BatchId = (SELECT Id FROM CurrentBatch) AND DeveloperId = @DeveloperId;

WITH CurrentBatch AS (
    SELECT b.Id FROM TblBatchDevelopers bd JOIN TblBatches b ON b.Id = bd.BatchId
    WHERE bd.DeveloperId = @DeveloperId ORDER BY b.StartDate DESC, b.Id DESC LIMIT 1
)
SELECT Status, TrainingDate, Remark FROM TblAttendanceRecords
WHERE BatchId = (SELECT Id FROM CurrentBatch) AND DeveloperId = @DeveloperId
ORDER BY TrainingDate DESC, Id DESC LIMIT 10;
