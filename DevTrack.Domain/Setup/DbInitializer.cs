using DevTrack.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevTrack.Domain;

public static class DbInitializer
{
    public static async Task InitializeAsync(DevTrackDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.TblDevelopers.AnyAsync(cancellationToken))
        {
            return;
        }

        var developers = new TblDevelopers[]
        {
            new TblDevelopers { DeveloperCode = "DEV001", FullName = "Alice Johnson", Email = "alice.j@example.com", Phone = "555-0101", IsActive = true, CreatedAt = DateTime.Now },
            new TblDevelopers { DeveloperCode = "DEV002", FullName = "Bob Smith", Email = "bob.smith@example.com", Phone = "555-0102", IsActive = true, CreatedAt = DateTime.Now },
            new TblDevelopers { DeveloperCode = "DEV003", FullName = "Charlie Davis", Email = "charlie.d@example.com", Phone = "555-0103", IsActive = true, CreatedAt = DateTime.Now },
            new TblDevelopers { DeveloperCode = "DEV004", FullName = "Diana Prince", Email = "diana.p@example.com", Phone = "555-0104", IsActive = true, CreatedAt = DateTime.Now },
            new TblDevelopers { DeveloperCode = "DEV005", FullName = "Ethan Hunt", Email = "ethan.h@example.com", Phone = "555-0105", IsActive = true, CreatedAt = DateTime.Now },
            new TblDevelopers { DeveloperCode = "DEV006", FullName = "Fiona Gallagher", Email = "fiona.g@example.com", Phone = "555-0106", IsActive = true, CreatedAt = DateTime.Now },
            new TblDevelopers { DeveloperCode = "DEV007", FullName = "George Miller", Email = "george.m@example.com", Phone = "555-0107", IsActive = true, CreatedAt = DateTime.Now },
            new TblDevelopers { DeveloperCode = "DEV008", FullName = "Hannah Abbott", Email = "hannah.a@example.com", Phone = "555-0108", IsActive = true, CreatedAt = DateTime.Now }
        };

        context.TblDevelopers.AddRange(developers);
        await context.SaveChangesAsync(cancellationToken);

        var batches = new TblBatches[]
        {
            new TblBatches { BatchName = ".NET Full Stack - Spring 2026", MentorName = "John Doe", StartDate = new DateOnly(2026, 3, 1), EndDate = new DateOnly(2026, 5, 31), TrainingMonths = 3, DaysPerWeek = 2, MinAttendancePercent = 80, MonthlyLeaveAllowed = 2, CreatedAt = DateTime.Now },
            new TblBatches { BatchName = "React & Node.js - Summer 2026", MentorName = "Jane Smith", StartDate = new DateOnly(2026, 6, 1), EndDate = new DateOnly(2026, 8, 31), TrainingMonths = 3, DaysPerWeek = 3, MinAttendancePercent = 85, MonthlyLeaveAllowed = 1, CreatedAt = DateTime.Now }
        };

        context.TblBatches.AddRange(batches);
        await context.SaveChangesAsync(cancellationToken);

        var batchDevelopers = new TblBatchDevelopers[]
        {
            new TblBatchDevelopers { BatchId = batches[0].Id, DeveloperId = developers[0].Id },
            new TblBatchDevelopers { BatchId = batches[0].Id, DeveloperId = developers[1].Id },
            new TblBatchDevelopers { BatchId = batches[0].Id, DeveloperId = developers[2].Id },
            new TblBatchDevelopers { BatchId = batches[0].Id, DeveloperId = developers[3].Id },
            new TblBatchDevelopers { BatchId = batches[1].Id, DeveloperId = developers[4].Id },
            new TblBatchDevelopers { BatchId = batches[1].Id, DeveloperId = developers[5].Id },
            new TblBatchDevelopers { BatchId = batches[1].Id, DeveloperId = developers[6].Id },
            new TblBatchDevelopers { BatchId = batches[1].Id, DeveloperId = developers[7].Id }
        };

        context.TblBatchDevelopers.AddRange(batchDevelopers);
        await context.SaveChangesAsync(cancellationToken);

        var calendars = new TblTrainingCalendar[]
        {
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 2), DayType = "Class Day", IsAttendanceRequired = true, AssignmentTitle = "Intro to C#", Remark = "First day of training" },
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 4), DayType = "Class Day", IsAttendanceRequired = true, AssignmentTitle = "Generics & Collections", Remark = "Advanced C# topics" },
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 6), DayType = "Class Day", IsAttendanceRequired = true, AssignmentTitle = "LINQ Basics", Remark = "Introduction to querying" },
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 7), DayType = "Weekend", IsAttendanceRequired = false, Remark = "Saturday Holiday" },
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 8), DayType = "Weekend", IsAttendanceRequired = false, Remark = "Sunday Holiday" },
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 9), DayType = "Class Day", IsAttendanceRequired = true, Remark = "SQL Fundamentals" },
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 11), DayType = "Assignment Day", IsAttendanceRequired = false, AssignmentTitle = "C# Logic Test", AssignmentDueDate = new DateOnly(2026, 3, 15), Remark = "Weekly test" },
            new TblTrainingCalendar { BatchId = batches[0].Id, TrainingDate = new DateOnly(2026, 3, 13), DayType = "Class Day", IsAttendanceRequired = true, Remark = "SQL Advanced" },
            new TblTrainingCalendar { BatchId = batches[1].Id, TrainingDate = new DateOnly(2026, 6, 1), DayType = "Class Day", IsAttendanceRequired = true, Remark = "Intro to Web Development" },
            new TblTrainingCalendar { BatchId = batches[1].Id, TrainingDate = new DateOnly(2026, 6, 3), DayType = "Class Day", IsAttendanceRequired = true, Remark = "HTML5 & CSS3 Layouts" },
            new TblTrainingCalendar { BatchId = batches[1].Id, TrainingDate = new DateOnly(2026, 6, 5), DayType = "Assignment Day", IsAttendanceRequired = false, AssignmentTitle = "First Portfolio Website", AssignmentDueDate = new DateOnly(2026, 6, 12), Remark = "Design your own portfolio" }
        };

        context.TblTrainingCalendar.AddRange(calendars);
        await context.SaveChangesAsync(cancellationToken);

        var attendances = new TblAttendanceRecords[]
        {
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[0].Id, TrainingDate = new DateOnly(2026, 3, 2), Status = "Present", Remark = "Arrived on time", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[1].Id, TrainingDate = new DateOnly(2026, 3, 2), Status = "Present", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[2].Id, TrainingDate = new DateOnly(2026, 3, 2), Status = "Absent", Remark = "No reason provided", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[3].Id, TrainingDate = new DateOnly(2026, 3, 2), Status = "Present", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[0].Id, TrainingDate = new DateOnly(2026, 3, 4), Status = "Present", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[1].Id, TrainingDate = new DateOnly(2026, 3, 4), Status = "Leave", Remark = "Medical issues", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[2].Id, TrainingDate = new DateOnly(2026, 3, 4), Status = "Present", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[0].Id, DeveloperId = developers[3].Id, TrainingDate = new DateOnly(2026, 3, 4), Status = "Present", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[1].Id, DeveloperId = developers[4].Id, TrainingDate = new DateOnly(2026, 6, 1), Status = "Present", Remark = "Excited to start", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[1].Id, DeveloperId = developers[5].Id, TrainingDate = new DateOnly(2026, 6, 1), Status = "Present", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[1].Id, DeveloperId = developers[6].Id, TrainingDate = new DateOnly(2026, 6, 1), Status = "Present", CreatedAt = DateTime.Now },
            new TblAttendanceRecords { BatchId = batches[1].Id, DeveloperId = developers[7].Id, TrainingDate = new DateOnly(2026, 6, 1), Status = "Present", CreatedAt = DateTime.Now }
        };

        context.TblAttendanceRecords.AddRange(attendances);
        await context.SaveChangesAsync(cancellationToken);

        var leaves = new TblLeaveRecords[]
        {
            new TblLeaveRecords { BatchId = batches[0].Id, DeveloperId = developers[1].Id, LeaveDate = new DateOnly(2026, 3, 9), Reason = "Sick leave - Flu", ApprovedBy = "John Doe", ApprovedAt = DateTime.Now, Status = "Approved" },
            new TblLeaveRecords { BatchId = batches[1].Id, DeveloperId = developers[5].Id, LeaveDate = new DateOnly(2026, 6, 3), Reason = "Family Emergency", ApprovedBy = "Jane Smith", ApprovedAt = DateTime.Now, Status = "Approved" }
        };

        context.TblLeaveRecords.AddRange(leaves);
        await context.SaveChangesAsync(cancellationToken);

        var submissions = new TblAssignmentSubmissions[]
        {
            new TblAssignmentSubmissions { BatchId = batches[0].Id, DeveloperId = developers[0].Id, TrainingDate = new DateOnly(2026, 3, 11), IsSubmitted = true, SubmissionDate = new DateTime(2026, 3, 11, 14, 0, 0), Score = 95, Feedback = "Excellent logic implementation!" },
            new TblAssignmentSubmissions { BatchId = batches[0].Id, DeveloperId = developers[1].Id, TrainingDate = new DateOnly(2026, 3, 11), IsSubmitted = true, SubmissionDate = new DateTime(2026, 3, 12, 9, 30, 0), Score = 88, Feedback = "Good work, but watch out for edge cases." },
            new TblAssignmentSubmissions { BatchId = batches[1].Id, DeveloperId = developers[4].Id, TrainingDate = new DateOnly(2026, 6, 5), IsSubmitted = true, SubmissionDate = new DateTime(2026, 6, 6, 10, 0, 0), Score = 90, Feedback = "Very creative design!" }
        };

        context.TblAssignmentSubmissions.AddRange(submissions);
        await context.SaveChangesAsync(cancellationToken);
    }
}
