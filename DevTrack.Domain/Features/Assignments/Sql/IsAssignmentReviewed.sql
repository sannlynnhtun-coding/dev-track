SELECT EXISTS(SELECT 1 FROM TblAssignmentSubmissions
    WHERE BatchId=@BatchId
    AND DeveloperId=@DeveloperId
    AND TrainingDate=@TrainingDate
    AND Score IS NOT NULL);
