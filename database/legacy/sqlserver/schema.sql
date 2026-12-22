IF OBJECT_ID(N'dbo.TblDevelopers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TblDevelopers (
        Id INT IDENTITY PRIMARY KEY,
        DeveloperCode NVARCHAR(50) NULL,
        FullName NVARCHAR(150) NOT NULL,
        Email NVARCHAR(150) NULL,
        Phone NVARCHAR(50) NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME DEFAULT SYSUTCDATETIME()
    );
END

IF OBJECT_ID(N'dbo.TblBatches', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TblBatches (
        Id INT IDENTITY PRIMARY KEY,
        BatchName NVARCHAR(150) NOT NULL,
        MentorName NVARCHAR(150),
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        TrainingMonths INT,
        DaysPerWeek INT DEFAULT 2,
        MinAttendancePercent INT DEFAULT 80,
        MonthlyLeaveAllowed INT DEFAULT 2,
        CreatedAt DATETIME DEFAULT SYSUTCDATETIME()
    );
END

IF OBJECT_ID(N'dbo.TblBatchDevelopers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TblBatchDevelopers (
        Id INT IDENTITY PRIMARY KEY,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,

        FOREIGN KEY (BatchId) REFERENCES dbo.TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES dbo.TblDevelopers(Id)
    );
END

IF OBJECT_ID(N'dbo.TblTrainingCalendar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TblTrainingCalendar (
        Id INT IDENTITY PRIMARY KEY,
        BatchId INT NOT NULL,
        TrainingDate DATE NOT NULL,
        DayType NVARCHAR(50) NOT NULL,
        IsAttendanceRequired BIT DEFAULT 0,
        AssignmentTitle NVARCHAR(250) NULL,
        AssignmentDueDate DATE NULL,
        Remark NVARCHAR(500) NULL,
        FOREIGN KEY (BatchId) REFERENCES dbo.TblBatches(Id)
    );
END

IF OBJECT_ID(N'dbo.TblAttendanceRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TblAttendanceRecords (
        Id INT IDENTITY PRIMARY KEY,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,
        TrainingDate DATE NOT NULL,
        Status NVARCHAR(50) NOT NULL,
        Remark NVARCHAR(500) NULL,
        CreatedAt DATETIME DEFAULT SYSUTCDATETIME(),
        FOREIGN KEY (BatchId) REFERENCES dbo.TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES dbo.TblDevelopers(Id)
    );
END

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.TblAttendanceRecords')
      AND name = N'IX_AttendanceRecords_BatchId_TrainingDate_DeveloperId'
)
BEGIN
    CREATE UNIQUE INDEX IX_AttendanceRecords_BatchId_TrainingDate_DeveloperId
        ON dbo.TblAttendanceRecords (BatchId, TrainingDate, DeveloperId);
END

IF OBJECT_ID(N'dbo.TblAssignmentSubmissions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TblAssignmentSubmissions (
        Id INT IDENTITY PRIMARY KEY,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,
        TrainingDate DATE NOT NULL,
        IsSubmitted BIT DEFAULT 0,
        SubmissionDate DATETIME NULL,
        Score INT NULL,
        Feedback NVARCHAR(500) NULL,
        FOREIGN KEY (BatchId) REFERENCES dbo.TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES dbo.TblDevelopers(Id)
    );
END

IF OBJECT_ID(N'dbo.TblLeaveRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TblLeaveRecords (
        Id INT IDENTITY PRIMARY KEY,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,
        LeaveDate DATE NOT NULL,
        Reason NVARCHAR(500),
        ApprovedBy NVARCHAR(150),
        ApprovedAt DATETIME NULL,
        FOREIGN KEY (BatchId) REFERENCES dbo.TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES dbo.TblDevelopers(Id)
    );
END

GO

IF OBJECT_ID(N'dbo.TblRoles') IS NULL
    CREATE TABLE dbo.TblRoles (Id int IDENTITY PRIMARY KEY, RoleName nvarchar(100) NOT NULL UNIQUE);
IF OBJECT_ID(N'dbo.TblPermissions') IS NULL
    CREATE TABLE dbo.TblPermissions (Id int IDENTITY PRIMARY KEY, PermissionName nvarchar(100) NOT NULL UNIQUE);
IF OBJECT_ID(N'dbo.TblUsers') IS NULL
    CREATE TABLE dbo.TblUsers (
        Id int IDENTITY PRIMARY KEY, Username nvarchar(150) NOT NULL UNIQUE,
        DisplayName nvarchar(150) NOT NULL, PasswordHash nvarchar(200) NOT NULL,
        RoleId int NOT NULL REFERENCES dbo.TblRoles(Id), IsActive bit NOT NULL DEFAULT 1);
IF OBJECT_ID(N'dbo.TblRolePermissions') IS NULL
    CREATE TABLE dbo.TblRolePermissions (
        RoleId int NOT NULL REFERENCES dbo.TblRoles(Id), PermissionId int NOT NULL REFERENCES dbo.TblPermissions(Id),
        Id int IDENTITY PRIMARY KEY, UNIQUE (RoleId, PermissionId));
IF OBJECT_ID(N'dbo.TblAccessSessions') IS NULL
BEGIN
    CREATE TABLE dbo.TblAccessSessions (
        TokenHash varchar(64) NOT NULL PRIMARY KEY, UserId int NOT NULL REFERENCES dbo.TblUsers(Id) ON DELETE CASCADE,
        ExpiresAtUtc datetime2 NOT NULL, IsRevoked bit NOT NULL DEFAULT 0);
    CREATE INDEX IX_TblAccessSessions_ExpiresAtUtc ON dbo.TblAccessSessions(ExpiresAtUtc);
END;
GO
