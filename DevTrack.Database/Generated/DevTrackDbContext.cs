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
            entity.HasKey(e => e.TokenHash).HasName("PK__TblAcces__BCB33F9339E5358A");

            entity.HasIndex(e => e.ExpiresAtUtc, "IX_TblAccessSessions_ExpiresAtUtc");

            entity.Property(e => e.TokenHash)
                .HasMaxLength(64)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.TblAccessSessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__TblAccess__UserI__656C112C");
        });

        modelBuilder.Entity<TblAssignmentSubmissions>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblAssig__3214EC0704487F85");

            entity.Property(e => e.Feedback).HasMaxLength(500);
            entity.Property(e => e.IsSubmitted).HasDefaultValue(false);
            entity.Property(e => e.SubmissionDate).HasColumnType("datetime");

            entity.HasOne(d => d.Batch).WithMany(p => p.TblAssignmentSubmissions)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblAssign__Batch__4E88ABD4");

            entity.HasOne(d => d.Developer).WithMany(p => p.TblAssignmentSubmissions)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblAssign__Devel__4F7CD00D");
        });

        modelBuilder.Entity<TblAttendanceRecords>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblAtten__3214EC07401B5AE6");

            entity.HasIndex(e => new { e.BatchId, e.TrainingDate, e.DeveloperId }, "IX_AttendanceRecords_BatchId_TrainingDate_DeveloperId").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Batch).WithMany(p => p.TblAttendanceRecords)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblAttend__Batch__49C3F6B7");

            entity.HasOne(d => d.Developer).WithMany(p => p.TblAttendanceRecords)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblAttend__Devel__4AB81AF0");
        });

        modelBuilder.Entity<TblBatchDevelopers>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblBatch__3214EC0765E68A19");

            entity.HasOne(d => d.Batch).WithMany(p => p.TblBatchDevelopers)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblBatchD__Batch__412EB0B6");

            entity.HasOne(d => d.Developer).WithMany(p => p.TblBatchDevelopers)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblBatchD__Devel__4222D4EF");
        });

        modelBuilder.Entity<TblBatches>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblBatch__3214EC07066BA06D");

            entity.Property(e => e.BatchName).HasMaxLength(150);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnType("datetime");
            entity.Property(e => e.DaysPerWeek).HasDefaultValue(2);
            entity.Property(e => e.MentorName).HasMaxLength(150);
            entity.Property(e => e.MinAttendancePercent).HasDefaultValue(80);
            entity.Property(e => e.MonthlyLeaveAllowed).HasDefaultValue(2);
        });

        modelBuilder.Entity<TblDevelopers>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblDevel__3214EC070D1B8CA0");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeveloperCode).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<TblLeaveRecords>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblLeave__3214EC0796CCA56E");

            entity.Property(e => e.ApprovedAt).HasColumnType("datetime");
            entity.Property(e => e.ApprovedBy).HasMaxLength(150);
            entity.Property(e => e.Reason).HasMaxLength(500);

            entity.HasOne(d => d.Batch).WithMany(p => p.TblLeaveRecords)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblLeaveR__Batch__52593CB8");

            entity.HasOne(d => d.Developer).WithMany(p => p.TblLeaveRecords)
                .HasForeignKey(d => d.DeveloperId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblLeaveR__Devel__534D60F1");
        });

        modelBuilder.Entity<TblPermissions>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblPermi__3214EC07D58F78FD");

            entity.HasIndex(e => e.PermissionName, "UQ__TblPermi__0FFDA3571CC6C837").IsUnique();

            entity.Property(e => e.PermissionName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblRolePermissions>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblRoleP__3214EC07D7981FBF");

            entity.HasIndex(e => new { e.RoleId, e.PermissionId }, "UQ__TblRoleP__6400A1A949DEF01E").IsUnique();

            entity.HasOne(d => d.Permission).WithMany(p => p.TblRolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblRolePe__Permi__628FA481");

            entity.HasOne(d => d.Role).WithMany(p => p.TblRolePermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblRolePe__RoleI__619B8048");
        });

        modelBuilder.Entity<TblRoles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblRoles__3214EC07A6A72060");

            entity.HasIndex(e => e.RoleName, "UQ__TblRoles__8A2B616044EEE0C7").IsUnique();

            entity.Property(e => e.RoleName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblTrainingCalendar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblTrain__3214EC0748DA80ED");

            entity.Property(e => e.AssignmentTitle).HasMaxLength(250);
            entity.Property(e => e.DayType).HasMaxLength(50);
            entity.Property(e => e.IsAttendanceRequired).HasDefaultValue(false);
            entity.Property(e => e.Remark).HasMaxLength(500);

            entity.HasOne(d => d.Batch).WithMany(p => p.TblTrainingCalendar)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblTraini__Batch__45F365D3");
        });

        modelBuilder.Entity<TblUsers>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TblUsers__3214EC07B413F448");

            entity.HasIndex(e => e.Username, "UQ__TblUsers__536C85E4F22FDB98").IsUnique();

            entity.Property(e => e.DisplayName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(200);
            entity.Property(e => e.Username).HasMaxLength(150);

            entity.HasOne(d => d.Role).WithMany(p => p.TblUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TblUsers__RoleId__5CD6CB2B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
