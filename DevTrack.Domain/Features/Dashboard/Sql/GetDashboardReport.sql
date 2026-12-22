SELECT
    b.Id, b.BatchName, COALESCE(b.MentorName, 'Unassigned') AS MentorName,
    (SELECT COUNT(*) FROM TblBatchDevelopers bd WHERE bd.BatchId = b.Id) AS DeveloperCount,
    0.0 AS AverageAttendance
FROM TblBatches b ORDER BY b.CreatedAt DESC, b.Id DESC;
