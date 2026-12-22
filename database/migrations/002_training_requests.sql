ALTER TABLE TblAssignmentSubmissions ADD COLUMN SubmissionText NVARCHAR(4000) NULL;
ALTER TABLE TblLeaveRecords ADD COLUMN Status NVARCHAR(20) NOT NULL DEFAULT 'Pending';
ALTER TABLE TblLeaveRecords ADD COLUMN DecisionNote NVARCHAR(500) NULL;
UPDATE TblLeaveRecords SET Status='Approved' WHERE ApprovedAt IS NOT NULL;
CREATE UNIQUE INDEX IX_Submissions_Batch_Developer_Date ON TblAssignmentSubmissions(BatchId, DeveloperId, TrainingDate);
CREATE UNIQUE INDEX IX_Leaves_Batch_Developer_Date ON TblLeaveRecords(BatchId, DeveloperId, LeaveDate);
