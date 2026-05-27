using DeskWorkout.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeskWorkout.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<CompletionLog> CompletionLogs => Set<CompletionLog>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.DisplayName).HasMaxLength(100).IsRequired();
        });

        // Exercise
        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Category).HasMaxLength(50);

            entity.HasOne(e => e.CreatedByUser)
                .WithMany(u => u.Exercises)
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // CompletionLog
        modelBuilder.Entity<CompletionLog>(entity =>
        {
            entity.HasOne(cl => cl.User)
                .WithMany(u => u.CompletionLogs)
                .HasForeignKey(cl => cl.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cl => cl.Exercise)
                .WithMany(e => e.CompletionLogs)
                .HasForeignKey(cl => cl.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserSettings
        modelBuilder.Entity<UserSettings>(entity =>
        {
            entity.HasIndex(us => us.UserId).IsUnique();

            entity.HasOne(us => us.User)
                .WithOne(u => u.Settings)
                .HasForeignKey<UserSettings>(us => us.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Workout
        modelBuilder.Entity<Workout>(entity =>
        {
            entity.Property(w => w.Name).HasMaxLength(100).IsRequired();

            entity.HasOne(w => w.User)
                .WithMany(u => u.Workouts)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // WorkoutExercise
        modelBuilder.Entity<WorkoutExercise>(entity =>
        {
            entity.HasOne(we => we.Workout)
                .WithMany(w => w.WorkoutExercises)
                .HasForeignKey(we => we.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(we => we.Exercise)
                .WithMany(e => e.WorkoutExercises)
                .HasForeignKey(we => we.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed predefined exercises
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<Exercise>().HasData(
            new Exercise { Id = 1, Name = "Pushups", Description = "Standard pushups on the floor", Category = "Upper Body", DefaultReps = 10, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 2, Name = "Squats", Description = "Bodyweight squats", Category = "Lower Body", DefaultReps = 15, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 3, Name = "Neck Stretch", Description = "Gently tilt head side to side, hold each side", Category = "Stretching", DefaultReps = 5, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 4, Name = "Shoulder Rolls", Description = "Roll shoulders forward and backward", Category = "Stretching", DefaultReps = 10, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 5, Name = "Calf Raises", Description = "Stand and raise up on your toes", Category = "Lower Body", DefaultReps = 15, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 6, Name = "Tricep Dips", Description = "Use a chair for tricep dips", Category = "Upper Body", DefaultReps = 10, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 7, Name = "Wall Sit", Description = "Lean against a wall in sitting position", Category = "Lower Body", DefaultReps = 1, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 8, Name = "Plank", Description = "Hold a plank position", Category = "Core", DefaultReps = 1, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 9, Name = "Jumping Jacks", Description = "Full body jumping jacks", Category = "Cardio", DefaultReps = 20, IsPredefined = true, CreatedAtUtc = seedDate },
            new Exercise { Id = 10, Name = "Wrist Stretch", Description = "Extend arm and gently pull fingers back", Category = "Stretching", DefaultReps = 5, IsPredefined = true, CreatedAtUtc = seedDate }
        );
    }
}
