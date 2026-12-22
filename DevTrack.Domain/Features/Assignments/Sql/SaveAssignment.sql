INSERT INTO TblAssignmentSubmissions(BatchId,DeveloperId,TrainingDate,IsSubmitted,SubmissionDate,SubmissionText) VALUES(@BatchId,@DeveloperId,@TrainingDate,1,@Now,@SubmissionText)
    ON CONFLICT (BatchId,DeveloperId,TrainingDate)
    DO UPDATE
    SET IsSubmitted=1, SubmissionDate=@Now, SubmissionText=@SubmissionText;
