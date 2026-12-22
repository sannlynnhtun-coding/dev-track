SELECT d.Id AS DeveloperId, d.FullName, COALESCE(a.Status, 'Present') AS Status,
    COALESCE(a.Remark, '') AS Remark
FROM TblBatchDevelopers bd JOIN TblDevelopers d ON d.Id = bd.DeveloperId
LEFT JOIN TblAttendanceRecords a ON a.BatchId = bd.BatchId AND a.DeveloperId = d.Id AND a.TrainingDate = date(@TrainingDate)
WHERE bd.BatchId = @BatchId ORDER BY d.FullName, d.Id;
