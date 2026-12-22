SELECT COUNT(*) FROM TblTrainingCalendar WHERE BatchId = @BatchId;
SELECT c.Id, c.BatchId, c.TrainingDate, c.DayType,
    COALESCE(c.IsAttendanceRequired, 0) AS IsAttendanceRequired,
    c.AssignmentTitle, c.AssignmentDueDate, c.Remark,
    CASE WHEN EXISTS (SELECT 1 FROM TblAttendanceRecords a
        WHERE a.BatchId = @BatchId AND a.TrainingDate = c.TrainingDate) THEN 1 ELSE 0 END AS IsAttendanceMarked
FROM TblTrainingCalendar c WHERE c.BatchId = @BatchId
ORDER BY c.TrainingDate, c.Id
LIMIT @PageSize OFFSET (CAST(@PageNumber AS INTEGER) - 1) * @PageSize;
