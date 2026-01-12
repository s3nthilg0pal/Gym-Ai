using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Gym.Api.Data.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    
    public virtual DbSet<Entry> Entries { get; set; }

    public virtual DbSet<Goal> Goals { get; set; }

    public virtual DbSet<Milestone> Milestones { get; set; }

    public virtual DbSet<TodoItem> TodoItems { get; set; }

    public virtual DbSet<TodoList> TodoLists { get; set; }

    public virtual DbSet<Workout> Workouts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Entry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("entries_pkey");

            entity.ToTable("entries");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Visited).HasColumnName("visited");
            entity.Property(e => e.WorkoutId).HasColumnName("workout_id");

            entity.HasOne(d => d.Workout).WithMany(p => p.Entries)
                .HasForeignKey(d => d.WorkoutId)
                .HasConstraintName("fk_entries_workout");
        });

        modelBuilder.Entity<Goal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("goals_pkey");

            entity.ToTable("goals");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<Milestone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("milestones_pkey");

            entity.ToTable("milestones");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GoalId).HasColumnName("goal_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Target).HasColumnName("target");

            entity.HasOne(d => d.Goal).WithMany(p => p.Milestones)
                .HasForeignKey(d => d.GoalId)
                .HasConstraintName("fk_goals_milestones");
        });

        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.HasIndex(e => e.ListId, "IX_TodoItems_ListId");

            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.List).WithMany(p => p.TodoItems).HasForeignKey(d => d.ListId);
        });

        modelBuilder.Entity<TodoList>(entity =>
        {
            entity.Property(e => e.ColourCode).HasColumnName("Colour_Code");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<Workout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workouts_pkey");

            entity.ToTable("workouts");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
