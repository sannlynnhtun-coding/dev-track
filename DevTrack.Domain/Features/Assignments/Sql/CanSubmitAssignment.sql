SELECT EXISTS(SELECT 1 FROM TblBatchDevelopers bd
    JOIN TblTrainingCalendar c ON c.BatchId=bd.BatchId
    WHERE bd.BatchId=@BatchId
    AND bd.DeveloperId=@DeveloperId
    AND c.TrainingDate=@TrainingDate
    AND c.IsAttendanceRequired=1
    AND trim(COALESCE(c.AssignmentTitle,''))<>'');
