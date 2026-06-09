using App.Domain;
using App.Domain.Identity;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF;

public class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid>, IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = default!;

    public DbSet<Exercise> Exercises { get; set; } = default!;
    public DbSet<Workout> Workouts { get; set; } = default!;
    public DbSet<ExerciseInWorkout> ExercisesInWorkout { get; set; } = default!;
    public DbSet<WorkoutPlan> WorkoutPlans { get; set; } = default!;
    public DbSet<WorkoutPlanAndConfRelation> WorkoutPlanAndConfRelations { get; set; } = default!;
    public DbSet<WorkoutEntry> WorkoutEntries { get; set; } = default!;
    public DbSet<WorkoutEntrySet> WorkoutEntrySets { get; set; } = default!;
    public DbSet<WorkoutPlanAndGoalRelation> WorkoutPlanAndGoalRelations { get; set; } = default!;
    public DbSet<Ingredient> Ingredients { get; set; } = default!;
    public DbSet<IngredientInMeal> IngredientsInMeal { get; set; } = default!;
    public DbSet<Meal> Meals { get; set; } = default!;
    public DbSet<MealPlan> MealPlans { get; set; } = default!;
    public DbSet<MealEntry> MealEntries { get; set; } = default!;
    public DbSet<MealPlanAndGoalRelation> MealPlanAndGoalRelations { get; set; } = default!;
    public DbSet<HealthEntry> HealthEntries { get; set; } = default!;
    public DbSet<Goal> Goals { get; set; } = default!;
    public DbSet<Feedback> Feedbacks { get; set; } = default!;
    public DbSet<CoachTraineeRelation> CoachTraineeRelations { get; set; } = default!;
    public DbSet<AppRefreshToken> RefreshTokens { get; set; } = default!;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Disable cascade delete globally
        foreach (var relationship in builder.Model
                     .GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // Helper for non-nullable LangStr properties
        void ConfigLangStr<TEntity>(ModelBuilder b, string propertyName) where TEntity : class
        {
            b.Entity<TEntity>().Property<Base.Domain.LangStr>(propertyName)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<Base.Domain.LangStr>(v, (System.Text.Json.JsonSerializerOptions?)null)!
                )
                .HasColumnType("jsonb");
        }

        // Helper for nullable LangStr properties
        void ConfigLangStrNullable<TEntity>(ModelBuilder b, string propertyName) where TEntity : class
        {
            b.Entity<TEntity>().Property<Base.Domain.LangStr?>(propertyName)
                .HasConversion(
                    v => v == null ? null : System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                    v => v == null ? null : System.Text.Json.JsonSerializer.Deserialize<Base.Domain.LangStr>(v, (System.Text.Json.JsonSerializerOptions?)null)
                )
                .HasColumnType("jsonb");
        }

        ConfigLangStr<Exercise>(builder, nameof(Exercise.ExerciseName));
        ConfigLangStrNullable<Exercise>(builder, nameof(Exercise.ExerciseDesc));
        ConfigLangStr<Workout>(builder, nameof(Workout.WorkoutName));
        ConfigLangStrNullable<Workout>(builder, nameof(Workout.WorkoutDesc));
        ConfigLangStr<WorkoutPlan>(builder, nameof(WorkoutPlan.WorkoutPlanName));
        ConfigLangStrNullable<WorkoutPlan>(builder, nameof(WorkoutPlan.WorkoutPlanDesc));
        ConfigLangStr<Ingredient>(builder, nameof(Ingredient.IngredientName));
        ConfigLangStrNullable<Ingredient>(builder, nameof(Ingredient.IngredientDesc));
        ConfigLangStr<Meal>(builder, nameof(Meal.MealName));
        ConfigLangStrNullable<Meal>(builder, nameof(Meal.MealDesc));
        ConfigLangStr<MealPlan>(builder, nameof(MealPlan.MealPlanName));
        ConfigLangStrNullable<MealPlan>(builder, nameof(MealPlan.MealPlanDesc));
        ConfigLangStr<Goal>(builder, nameof(Goal.GoalName));
        ConfigLangStrNullable<Goal>(builder, nameof(Goal.GoalDesc));

        // Configure multiple FK relationships on AppUser to avoid ambiguity
        builder.Entity<Workout>()
            .HasOne(w => w.User)
            .WithMany()
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Workout>()
            .HasOne(w => w.Coach)
            .WithMany()
            .HasForeignKey(w => w.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<WorkoutPlan>()
            .HasOne(wp => wp.User)
            .WithMany()
            .HasForeignKey(wp => wp.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<WorkoutPlan>()
            .HasOne(wp => wp.Coach)
            .WithMany()
            .HasForeignKey(wp => wp.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<WorkoutEntry>()
            .HasOne(we => we.User)
            .WithMany()
            .HasForeignKey(we => we.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<WorkoutEntry>()
            .HasOne(we => we.Coach)
            .WithMany()
            .HasForeignKey(we => we.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Meal>()
            .HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Meal>()
            .HasOne(m => m.Coach)
            .WithMany()
            .HasForeignKey(m => m.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MealPlan>()
            .HasOne(mp => mp.User)
            .WithMany()
            .HasForeignKey(mp => mp.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MealPlan>()
            .HasOne(mp => mp.Coach)
            .WithMany()
            .HasForeignKey(mp => mp.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MealEntry>()
            .HasOne(me => me.User)
            .WithMany()
            .HasForeignKey(me => me.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MealEntry>()
            .HasOne(me => me.Coach)
            .WithMany()
            .HasForeignKey(me => me.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<HealthEntry>()
            .HasOne(he => he.User)
            .WithMany()
            .HasForeignKey(he => he.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<HealthEntry>()
            .HasOne(he => he.Coach)
            .WithMany()
            .HasForeignKey(he => he.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Goal>()
            .HasOne(g => g.User)
            .WithMany()
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Goal>()
            .HasOne(g => g.Coach)
            .WithMany()
            .HasForeignKey(g => g.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Feedback>()
            .HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Feedback>()
            .HasOne(f => f.Coach)
            .WithMany()
            .HasForeignKey(f => f.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CoachTraineeRelation>()
            .HasOne(c => c.Coach)
            .WithMany(u => u.CoachRelations)
            .HasForeignKey(c => c.CoachId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CoachTraineeRelation>()
            .HasOne(c => c.Trainee)
            .WithMany(u => u.TraineeRelations)
            .HasForeignKey(c => c.TraineeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
