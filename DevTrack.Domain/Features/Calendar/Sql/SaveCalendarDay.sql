UPDATE TblTrainingCalendar
    SET DayType=@DayType, IsAttendanceRequired=@IsRequired, AssignmentTitle=@AssignmentTitle, AssignmentDueDate=@AssignmentDueDate, Remark=@Remark
    WHERE Id=@Id;
