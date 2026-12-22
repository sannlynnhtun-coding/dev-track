using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DevTrack.Database.Entities;

public partial class DevTrackDbContext : DbContext
{
    public DevTrackDbContext(DbContextOptions<DevTrackDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblAccessSessions> TblAccessSessions { get; set; }

    public virtual DbSet<TblAssignmentSubmissions> TblAssignmentSubmissions { get; set; }

    public virtual DbSet<TblAttendanceRecords> TblAttendanceRecords { get; set; }

    public virtual DbSet<TblBatchDevelopers> TblBatchDevelopers { get; set; }

    public virtual DbSet<TblBatches> TblBatches { get; set; }

    public virtual DbSet<TblDevelopers> TblDevelopers { get; set; }

    public virtual DbSet<TblLeaveRecords> TblLeaveRecords { get; set; }

    public virtual DbSet<TblPermissions> TblPermissions { get; set; }

    public virtual DbSet<TblRolePermissions> TblRolePermissions { get; set; }

    public virtual DbSet<TblRoles> TblRoles { get; set; }

    public virtual DbSet<TblTrainingCalendar> TblTrainingCalendar { get; set; }

    public virtual DbSet<TblUsers> TblUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblAccessSessions>(entity =>
        {
            entity.HasKey(e => e.TokenHash);

            entity.HasIndex(e => e.ExpiresAtUtc, "IX_TblAccessSessions_ExpiresAtUtc");

            entity.Property(e => e.TokenHash).HasColumnType("varchar(64)");
            entity.Property(e => e.ExpiresAtUtc).HasColumnType("datetime2");
            entity.Property(e => e.IsRevoked).HasColumnType("bit");
            entity.Property(e => e.UserId).HasColumnType("INT");

            entity.HasOne(d => d.User).WithMany(p => p.TblAccessSessions).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<TblAssignmentSubmissions>(entity =>
        {
            entity.HasIndex(e => new { e.BatchId, e.DeveloperId, e.TrainingDate }, "IX_Submissions_Batch_Developer_Date").IsUnique();

            entity.Property(e => e.BatchId).HasColumnType("INT");
            entity.Property(e => e.DeveloperId).HasColumnType("INT");
            entity.Property(e => e.Feedback).HasColumnType("NVARCHAR(500)");
            entity.Property(e => e.IsSubmitted)
                .HasDefaultValue(false)
                .HasColumnType("BIT");
            entity.Property(e => e.Score).HasColumnType("INT");
            entity.Property(e => e.SubmissionDate).HasColumnType("DATETIME");
            entity.Property(e => e.SubmissionText).HasColumnType("NVARCHAR(4000)");
            entity.Property(e => e.TrainingDate).HasColumnType("DATE");

            entity.HasOne(d => d.Batch).WithMany(p => p.TblAssignmentSubmissions)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Developer).WithMany(p => p.TblAssignmentSubmissions)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TblAttendanceRecords>(entity =>
        {
            entity.HasIndex(e => new { e.BatchId, e.TrainingDate, e.DeveloperId }, "IX_AttendanceRecords_BatchId_TrainingDate_DeveloperId").IsUnique();

            entity.Property(e => e.BatchId).HasColumnType("INT");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("DATETIME");
            entity.Property(e => e.DeveloperId).HasColumnType("INT");
            entity.Property(e => e.Remark).HasColumnType("NVARCHAR(500)");
            entity.Property(e => e.Status).HasColumnType("NVARCHAR(50)");
            entity.Property(e => e.TrainingDate).HasColumnType("DATE");

            entity.HasOne(d => d.Batch).WithMany(p => p.TblAttendanceRecords)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Developer).WithMany(p => p.TblAttendanceRecords)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TblBatchDevelopers>(entity =>
        {
            entity.Property(e => e.BatchId).HasColumnType("INT");
            entity.Property(e => e.DeveloperId).HasColumnType("INT");

            entity.HasOne(d => d.Batch).WithMany(p => p.TblBatchDevelopers)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Developer).WithMany(p => p.TblBatchDevelopers)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TblBatches>(entity =>
        {
            entity.Property(e => e.BatchName).HasColumnType("NVARCHAR(150)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("DATETIME");
            entity.Property(e => e.DaysPerWeek)
                .HasDefaultValue(2)
                .HasColumnType("INT");
            entity.Property(e => e.EndDate).HasColumnType("DATE");
            entity.Property(e => e.MentorName).HasColumnType("NVARCHAR(150)");
            entity.Property(e => e.MinAttendancePercent)
                .HasDefaultValue(80)
                .HasColumnType("INT");
            entity.Property(e => e.MonthlyLeaveAllowed)
                .HasDefaultValue(2)
                .HasColumnType("INT");
            entity.Property(e => e.StartDate).HasColumnType("DATE");
            entity.Property(e => e.TrainingMonths).HasColumnType("INT");
        });

        modelBuilder.Entity<TblDevelopers>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("DATETIME");
            entity.Property(e => e.DeveloperCode).HasColumnType("NVARCHAR(50)");
            entity.Property(e => e.Email).HasColumnType("NVARCHAR(150)");
            entity.Property(e => e.FullName).HasColumnType("NVARCHAR(150)");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnType("BIT");
            entity.Property(e => e.Phone).HasColumnType("NVARCHAR(50)");
        });

        modelBuilder.Entity<TblLeaveRecords>(entity =>
        {
            entity.HasIndex(e => new { e.BatchId, e.DeveloperId, e.LeaveDate }, "IX_Leaves_Batch_Developer_Date").IsUnique();

            entity.Property(e => e.ApprovedAt).HasColumnType("DATETIME");
            entity.Property(e => e.ApprovedBy).HasColumnType("NVARCHAR(150)");
            entity.Property(e => e.BatchId).HasColumnType("INT");
            entity.Property(e => e.DecisionNote).HasColumnType("NVARCHAR(500)");
            entity.Property(e => e.DeveloperId).HasColumnType("INT");
            entity.Property(e => e.LeaveDate).HasColumnType("DATE");
            entity.Property(e => e.Reason).HasColumnType("NVARCHAR(500)");
            entity.Property(e => e.Status)
                .HasDefaultValue("Pending")
                .HasColumnType("NVARCHAR(20)");

            entity.HasOne(d => d.Batch).WithMany(p => p.TblLeaveRecords)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Developer).WithMany(p => p.TblLeaveRecords)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TblPermissions>(entity =>
        {
            entity.HasIndex(e => e.PermissionName, "IX_TblPermissions_PermissionName").IsUnique();

            entity.Property(e => e.PermissionName)
                .UseCollation("NOCASE")
                .HasColumnType("nvarchar(100)");
        });

        modelBuilder.Entity<TblRolePermissions>(entity =>
        {
            entity.HasIndex(e => new { e.RoleId, e.PermissionId }, "IX_TblRolePermissions_RoleId_PermissionId").IsUnique();

            entity.Property(e => e.PermissionId).HasColumnType("INT");
            entity.Property(e => e.RoleId).HasColumnType("INT");

            entity.HasOne(d => d.Permission).WithMany(p => p.TblRolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Role).WithMany(p => p.TblRolePermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TblRoles>(entity =>
        {
            entity.HasIndex(e => e.RoleName, "IX_TblRoles_RoleName").IsUnique();

            entity.Property(e => e.RoleName)
                .UseCollation("NOCASE")
                .HasColumnType("nvarchar(100)");
        });

        modelBuilder.Entity<TblTrainingCalendar>(entity =>
        {
            entity.Property(e => e.AssignmentDueDate).HasColumnType("DATE");
            entity.Property(e => e.AssignmentTitle).HasColumnType("NVARCHAR(250)");
            entity.Property(e => e.BatchId).HasColumnType("INT");
            entity.Property(e => e.DayType).HasColumnType("NVARCHAR(50)");
            entity.Property(e => e.IsAttendanceRequired)
                .HasDefaultValue(false)
                .HasColumnType("BIT");
            entity.Property(e => e.Remark).HasColumnType("NVARCHAR(500)");
            entity.Property(e => e.TrainingDate).HasColumnType("DATE");

            entity.HasOne(d => d.Batch).WithMany(p => p.TblTrainingCalendar)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TblUsers>(entity =>
        {
            entity.HasIndex(e => e.Username, "IX_TblUsers_Username").IsUnique();

            entity.Property(e => e.DisplayName).HasColumnType("nvarchar(150)");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnType("bit");
            entity.Property(e => e.PasswordHash).HasColumnType("nvarchar(200)");
            entity.Property(e => e.RoleId).HasColumnType("INT");
            entity.Property(e => e.Username)
                .UseCollation("NOCASE")
                .HasColumnType("nvarchar(150)");

            entity.HasOne(d => d.Role).WithMany(p => p.TblUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
