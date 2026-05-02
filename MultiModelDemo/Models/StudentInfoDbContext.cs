using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MultiModelDemo.Models;

public partial class StudentInfoDbContext : DbContext
{
    public StudentInfoDbContext()
    {
    }

    public StudentInfoDbContext(DbContextOptions<StudentInfoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Course__2AA84FD1239FE50C");

            entity.ToTable("Course");

            entity.Property(e => e.CourseId).HasColumnName("courseId");
            entity.Property(e => e.CourseDuration)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("courseDuration");
            entity.Property(e => e.CourseFee).HasColumnName("courseFee");
            entity.Property(e => e.CourseName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("courseName");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Student");

            entity.Property(e => e.StuCourseId).HasColumnName("stuCourseId");
            entity.Property(e => e.StuDob).HasColumnName("stuDob");
            entity.Property(e => e.StuGender)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("stuGender");
            entity.Property(e => e.StuId)
                .ValueGeneratedOnAdd()
                .HasColumnName("stuId");
            entity.Property(e => e.StuName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("stuName");
            entity.Property(e => e.StuPhone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("stuPhone");

            entity.HasOne(d => d.StuCourse).WithMany()
                .HasForeignKey(d => d.StuCourseId)
                .HasConstraintName("FK__Student__stuCour__5DCAEF64");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
