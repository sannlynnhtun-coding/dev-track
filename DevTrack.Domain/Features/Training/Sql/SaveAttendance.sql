INSERT INTO TblAttendanceRecords (BatchId, DeveloperId, TrainingDate, Status, Remark)
VALUES (@BatchId, @DeveloperId, @TrainingDate, @Status, @Remark)
ON CONFLICT (BatchId, TrainingDate, DeveloperId)
DO UPDATE SET Status = excluded.Status, Remark = excluded.Remark;
