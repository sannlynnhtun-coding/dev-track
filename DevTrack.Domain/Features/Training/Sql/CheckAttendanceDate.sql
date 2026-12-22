SELECT COALESCE(MAX(CASE WHEN IsAttendanceRequired = 1 THEN 2 ELSE 1 END), 0) FROM TblTrainingCalendar WHERE BatchId = @BatchId AND TrainingDate = date(@TrainingDate);
