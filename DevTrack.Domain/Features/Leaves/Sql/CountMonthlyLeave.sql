SELECT COUNT(*) FROM TblLeaveRecords
    WHERE BatchId=@BatchId
    AND DeveloperId=@DeveloperId
    AND Status='Approved'
    AND substr(LeaveDate,1,7)=@Month;
