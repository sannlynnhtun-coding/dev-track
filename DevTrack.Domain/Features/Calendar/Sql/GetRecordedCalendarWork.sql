SELECT (SELECT COUNT(*) FROM TblAttendanceRecords
    WHERE BatchId=@BatchId
    AND TrainingDate=@Date) + (SELECT COUNT(*) FROM TblLeaveRecords
    WHERE BatchId=@BatchId
    AND LeaveDate=@Date);
