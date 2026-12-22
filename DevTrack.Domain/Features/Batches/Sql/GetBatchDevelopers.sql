SELECT d.Id AS DeveloperId, d.FullName, d.DeveloperCode,
    CASE WHEN bd.Id IS NULL THEN 0 ELSE 1 END AS IsAssigned
FROM TblDevelopers d
LEFT JOIN TblBatchDevelopers bd ON bd.DeveloperId = d.Id AND bd.BatchId = @BatchId
WHERE bd.Id IS NOT NULL OR (COALESCE(d.IsActive, 1) = 1
    AND NOT EXISTS (SELECT 1 FROM TblBatchDevelopers a WHERE a.DeveloperId = d.Id))
ORDER BY d.FullName, d.Id;
