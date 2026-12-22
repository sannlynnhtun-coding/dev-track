PRAGMA foreign_keys = ON;
PRAGMA journal_mode = WAL;


CREATE TABLE IF NOT EXISTS TblDevelopers (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        DeveloperCode NVARCHAR(50) NULL,
        FullName NVARCHAR(150) NOT NULL,
        Email NVARCHAR(150) NULL,
        Phone NVARCHAR(50) NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP

);

CREATE TABLE IF NOT EXISTS TblBatches (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        BatchName NVARCHAR(150) NOT NULL,
        MentorName NVARCHAR(150),
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        TrainingMonths INT,
        DaysPerWeek INT DEFAULT 2,
        MinAttendancePercent INT DEFAULT 80,
        MonthlyLeaveAllowed INT DEFAULT 2,
        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP

);

CREATE TABLE IF NOT EXISTS TblBatchDevelopers (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,

        FOREIGN KEY (BatchId) REFERENCES TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES TblDevelopers(Id)

);

CREATE TABLE IF NOT EXISTS TblTrainingCalendar (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        BatchId INT NOT NULL,
        TrainingDate DATE NOT NULL,
        DayType NVARCHAR(50) NOT NULL,
        IsAttendanceRequired BIT DEFAULT 0,
        AssignmentTitle NVARCHAR(250) NULL,
        AssignmentDueDate DATE NULL,
        Remark NVARCHAR(500) NULL,
        FOREIGN KEY (BatchId) REFERENCES TblBatches(Id)

);

CREATE TABLE IF NOT EXISTS TblAttendanceRecords (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,
        TrainingDate DATE NOT NULL,
        Status NVARCHAR(50) NOT NULL,
        Remark NVARCHAR(500) NULL,
        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
        FOREIGN KEY (BatchId) REFERENCES TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES TblDevelopers(Id)

);

CREATE TABLE IF NOT EXISTS TblAssignmentSubmissions (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,
        TrainingDate DATE NOT NULL,
        IsSubmitted BIT DEFAULT 0,
        SubmissionDate DATETIME NULL,
        Score INT NULL,
        Feedback NVARCHAR(500) NULL,
        SubmissionText NVARCHAR(4000) NULL,
        FOREIGN KEY (BatchId) REFERENCES TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES TblDevelopers(Id)

);

CREATE TABLE IF NOT EXISTS TblLeaveRecords (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        BatchId INT NOT NULL,
        DeveloperId INT NOT NULL,
        LeaveDate DATE NOT NULL,
        Reason NVARCHAR(500),
        ApprovedBy NVARCHAR(150),
        ApprovedAt DATETIME NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
        DecisionNote NVARCHAR(500) NULL,
        FOREIGN KEY (BatchId) REFERENCES TblBatches(Id),
        FOREIGN KEY (DeveloperId) REFERENCES TblDevelopers(Id)

);

CREATE TABLE IF NOT EXISTS TblRoles (Id INTEGER PRIMARY KEY AUTOINCREMENT, RoleName nvarchar(100) COLLATE NOCASE NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS TblPermissions (Id INTEGER PRIMARY KEY AUTOINCREMENT, PermissionName nvarchar(100) COLLATE NOCASE NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS TblUsers (
        Id INTEGER PRIMARY KEY AUTOINCREMENT, Username nvarchar(150) COLLATE NOCASE NOT NULL UNIQUE,
        DisplayName nvarchar(150) NOT NULL, PasswordHash nvarchar(200) NOT NULL,
        RoleId int NOT NULL REFERENCES TblRoles(Id), IsActive bit NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS TblRolePermissions (
        RoleId int NOT NULL REFERENCES TblRoles(Id), PermissionId int NOT NULL REFERENCES TblPermissions(Id),
        Id INTEGER PRIMARY KEY AUTOINCREMENT, UNIQUE (RoleId, PermissionId)
);

CREATE TABLE IF NOT EXISTS TblAccessSessions (
        TokenHash varchar(64) NOT NULL PRIMARY KEY, UserId int NOT NULL REFERENCES TblUsers(Id) ON DELETE CASCADE,
        ExpiresAtUtc datetime2 NOT NULL, IsRevoked bit NOT NULL DEFAULT 0
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_AttendanceRecords_BatchId_TrainingDate_DeveloperId ON TblAttendanceRecords (BatchId, TrainingDate, DeveloperId);

CREATE INDEX IF NOT EXISTS IX_TblAccessSessions_ExpiresAtUtc ON TblAccessSessions (ExpiresAtUtc);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Submissions_Batch_Developer_Date ON TblAssignmentSubmissions(BatchId, DeveloperId, TrainingDate);
CREATE UNIQUE INDEX IF NOT EXISTS IX_Leaves_Batch_Developer_Date ON TblLeaveRecords(BatchId, DeveloperId, LeaveDate);
PRAGMA user_version=2;
