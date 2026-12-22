SELECT TrainingDate FROM TblTrainingCalendar
WHERE BatchId = @BatchId AND IsAttendanceRequired = 1 ORDER BY TrainingDate DESC;
