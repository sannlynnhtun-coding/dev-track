SELECT l.Id,l.DeveloperId,d.FullName,l.LeaveDate,l.Reason,l.Status,l.ApprovedBy,l.DecisionNote
FROM TblLeaveRecords l JOIN TblDevelopers d ON d.Id=l.DeveloperId
WHERE l.BatchId=@BatchId ORDER BY l.LeaveDate DESC,d.FullName;
SELECT d.Id,d.FullName FROM TblBatchDevelopers bd JOIN TblDevelopers d ON d.Id=bd.DeveloperId
WHERE bd.BatchId=@BatchId ORDER BY d.FullName;
SELECT TrainingDate,DayType AS Title FROM TblTrainingCalendar WHERE BatchId=@BatchId AND IsAttendanceRequired=1 ORDER BY TrainingDate;
