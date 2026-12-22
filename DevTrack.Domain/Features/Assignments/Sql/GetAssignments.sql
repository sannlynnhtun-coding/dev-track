SELECT s.Id, s.DeveloperId, d.FullName, s.TrainingDate, s.SubmissionText, s.Score, s.Feedback
FROM TblAssignmentSubmissions s JOIN TblDevelopers d ON d.Id=s.DeveloperId
WHERE s.BatchId=@BatchId ORDER BY s.TrainingDate DESC, d.FullName;
SELECT d.Id, d.FullName FROM TblBatchDevelopers bd JOIN TblDevelopers d ON d.Id=bd.DeveloperId
WHERE bd.BatchId=@BatchId ORDER BY d.FullName;
SELECT TrainingDate, AssignmentTitle AS Title FROM TblTrainingCalendar
WHERE BatchId=@BatchId AND IsAttendanceRequired=1 AND trim(COALESCE(AssignmentTitle,''))<>'' ORDER BY TrainingDate;
