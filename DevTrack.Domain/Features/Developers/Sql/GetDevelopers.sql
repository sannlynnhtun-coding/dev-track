SELECT COUNT(*) FROM TblDevelopers;
SELECT Id, FullName, DeveloperCode, Email, COALESCE(IsActive, 1) AS IsActive
FROM TblDevelopers ORDER BY FullName, Id
LIMIT @PageSize OFFSET (CAST(@PageNumber AS INTEGER) - 1) * @PageSize;
