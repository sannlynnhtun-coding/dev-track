SELECT (SELECT COUNT(*) FROM TblBatches) AS TotalBatches,
    (SELECT COUNT(*) FROM TblDevelopers) AS TotalDevelopers,
    (SELECT COUNT(*) FROM TblBatches WHERE StartDate <= date(@Today) AND EndDate >= date(@Today)) AS ActiveBatches,
    COALESCE((SELECT SUM(CASE WHEN Status = 'Present' THEN 1.0 ELSE 0 END) * 100 / NULLIF(COUNT(*), 0)
        FROM TblAttendanceRecords), 0) AS OverallAttendanceRate;
SELECT
    b.Id, b.BatchName, COALESCE(b.MentorName, 'Unassigned') AS MentorName,
    (SELECT COUNT(*) FROM TblBatchDevelopers bd WHERE bd.BatchId = b.Id) AS DeveloperCount,
    COALESCE((SELECT ROUND(100.0 * SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END)
        / NULLIF(COUNT(*), 0), 2)
        FROM TblBatchDevelopers bd
        JOIN TblTrainingCalendar c ON c.BatchId = bd.BatchId AND c.IsAttendanceRequired = 1
        LEFT JOIN TblAttendanceRecords a ON a.BatchId = bd.BatchId
            AND a.DeveloperId = bd.DeveloperId AND a.TrainingDate = c.TrainingDate
        WHERE bd.BatchId = b.Id), 0.0) AS AverageAttendance
FROM TblBatches b ORDER BY b.CreatedAt DESC, b.Id DESC LIMIT 5;
SELECT strftime('%m/%d', TrainingDate) AS Date, PresentCount FROM (
    SELECT TrainingDate, SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) AS PresentCount
    FROM TblAttendanceRecords GROUP BY TrainingDate ORDER BY TrainingDate DESC LIMIT 7
) trend ORDER BY TrainingDate;
