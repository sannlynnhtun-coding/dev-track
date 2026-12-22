SELECT COUNT(*) FROM TblBatches;
SELECT Id, BatchName, MentorName, StartDate, EndDate, TrainingMonths
FROM TblBatches ORDER BY StartDate DESC, Id DESC
LIMIT @PageSize OFFSET (CAST(@PageNumber AS INTEGER) - 1) * @PageSize;
