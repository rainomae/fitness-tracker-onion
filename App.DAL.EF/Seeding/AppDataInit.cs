using App.Domain;
using App.Domain.Identity;
using Base.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Seeding;

public static class AppDataInit
{
    public static void DeleteDatabase(AppDbContext context)
    {
        context.Database.EnsureDeleted();
    }

    public static void MigrateDatabase(AppDbContext context)
    {
        context.Database.Migrate();
    }

    public static void SeedAppData(AppDbContext context)
    {
        // Seed exercises if none exist
        if (!context.Exercises.Any())
        {
            foreach (var (nameEn, nameEt, type, descEn) in InitialData.Exercises)
            {
                var exercise = new Exercise
                {
                    ExerciseName = new LangStr(nameEn, "en"),
                    ExerciseType = type,
                    ExerciseDesc = new LangStr(descEn, "en"),
                };
                exercise.ExerciseName.SetTranslation(nameEt, "et");
                context.Exercises.Add(exercise);
            }
            context.SaveChanges();
        }

        // Seed ingredients if none exist
        if (!context.Ingredients.Any())
        {
            foreach (var (nameEn, nameEt, kcal, protein, fat, carbs) in InitialData.Ingredients)
            {
                var ingredient = new Ingredient
                {
                    IngredientName = new LangStr(nameEn, "en"),
                    Kcal_100g = kcal,
                    Protein_100g = protein,
                    Fat_100g = fat,
                    Carbs_100g = carbs,
                };
                ingredient.IngredientName.SetTranslation(nameEt, "et");
                context.Ingredients.Add(ingredient);
            }
            context.SaveChanges();
        }

        // Seed trainee user data (meals, meal plan, workouts, workout plan)
        var traineeUser = context.Users.FirstOrDefault(u => u.Email == "trainee@fitness.ee");
        if (traineeUser == null) return;

        var coachUser = context.Users.FirstOrDefault(u => u.Email == "coach@fitness.ee");
        var coachId = coachUser?.Id;

        SeedTraineeMeals(context, traineeUser.Id, coachId);
        SeedTraineeWorkouts(context, traineeUser.Id, coachId);
        SeedTraineeMealEntries(context, traineeUser.Id);
        SeedTraineeWorkoutEntries(context, traineeUser.Id);
        SeedTraineeHealthEntries(context, traineeUser.Id);

        if (coachUser != null)
        {
            SeedCoachTraineeRelation(context, coachUser.Id, traineeUser.Id);
        }
    }

    private static void SeedTraineeMealEntries(AppDbContext context, Guid traineeId)
    {
        if (context.MealEntries.Any(e => e.UserId == traineeId)) return;

        var meals = context.Meals.Where(m => m.UserId == traineeId).ToList();
        if (meals.Count == 0) return;

        var plan = context.MealPlans.FirstOrDefault(p => p.UserId == traineeId && p.DeleteTime == null);
        var today = DateTime.UtcNow.Date;

        var entries = new List<MealEntry>();
        // Last 7 days: log each meal around typical times
        for (int d = 0; d < 7; d++)
        {
            var day = today.AddDays(-d);
            foreach (var (meal, hour) in meals.Select((m, i) => (m, i switch { 0 => 8, 1 => 12, 2 => 19, _ => 16 })))
            {
                entries.Add(new MealEntry
                {
                    MealId = meal.Id,
                    MealPlanId = plan?.Id,
                    UserId = traineeId,
                    MealEntryDate = DateTime.SpecifyKind(day.AddHours(hour), DateTimeKind.Utc),
                });
            }
        }
        context.MealEntries.AddRange(entries);
        context.SaveChanges();
    }

    private static void SeedTraineeWorkoutEntries(AppDbContext context, Guid traineeId)
    {
        if (context.WorkoutEntries.Any(e => e.UserId == traineeId)) return;

        var workouts = context.Workouts.Where(w => w.UserId == traineeId).ToList();
        if (workouts.Count == 0) return;

        var plan = context.WorkoutPlans.FirstOrDefault(p => p.UserId == traineeId && p.DeleteTime == null);

        if (plan != null && !context.WorkoutPlanAndConfRelations.Any(r => r.WorkoutPlanId == plan.Id))
        {
            var rels = workouts.Select((w, i) => new WorkoutPlanAndConfRelation
            {
                WorkoutId = w.Id,
                WorkoutPlanId = plan.Id,
                WorkoutPlanDate = DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(-7 + i * 2), DateTimeKind.Utc),
            }).ToList();
            context.WorkoutPlanAndConfRelations.AddRange(rels);
            context.SaveChanges();
        }

        var today = DateTime.UtcNow.Date;
        var entries = new List<WorkoutEntry>();
        var sets = new List<WorkoutEntrySet>();

        // Log one workout every other day for the past 10 days, rotating through workouts
        for (int d = 0; d < 10; d += 2)
        {
            var workout = workouts[(d / 2) % workouts.Count];
            var planned = context.ExercisesInWorkout
                .Where(x => x.WorkoutId == workout.Id && x.DeleteTime == null)
                .ToList();

            var entry = new WorkoutEntry
            {
                WorkoutId = workout.Id,
                UserId = traineeId,
                Since = DateTime.SpecifyKind(today.AddDays(-d).AddHours(17), DateTimeKind.Utc),
                Notes = d == 0 ? "Felt strong today" : null,
            };
            entries.Add(entry);

            foreach (var p in planned)
            {
                sets.Add(new WorkoutEntrySet
                {
                    WorkoutEntryId = entry.Id,
                    ExerciseId = p.ExerciseId,
                    Sets = p.Sets,
                    Reps = p.Reps,
                    Weight = p.Weight,
                    ValueUnit = "kg",
                });
            }
        }

        context.WorkoutEntries.AddRange(entries);
        context.SaveChanges();
        context.WorkoutEntrySets.AddRange(sets);
        context.SaveChanges();
    }

    private static void SeedTraineeHealthEntries(AppDbContext context, Guid traineeId)
    {
        if (context.HealthEntries.Any(e => e.UserId == traineeId)) return;

        var today = DateTime.UtcNow.Date;
        var rng = new Random(42);
        var entries = new List<HealthEntry>();
        for (int d = 0; d < 14; d++)
        {
            entries.Add(new HealthEntry
            {
                UserId = traineeId,
                Since = DateTime.SpecifyKind(today.AddDays(-d).AddHours(7), DateTimeKind.Utc),
                BodyWeightKg = 82.5m - (decimal)(d * 0.05),
                HoursOfSleep = 6.5m + (decimal)(rng.NextDouble() * 2),
                RestingHeartRate = 58 + rng.Next(0, 8),
                FeelingOrGoal = d % 3 == 0 ? "Energized" : d % 3 == 1 ? "Tired" : "Normal",
            });
        }
        context.HealthEntries.AddRange(entries);
        context.SaveChanges();
    }

    private static void SeedCoachTraineeRelation(AppDbContext context, Guid coachId, Guid traineeId)
    {
        if (context.CoachTraineeRelations.Any(r => r.CoachId == coachId && r.TraineeId == traineeId
                                                   && r.DeleteTime == null)) return;
        context.CoachTraineeRelations.Add(new CoachTraineeRelation
        {
            CoachId = coachId,
            TraineeId = traineeId,
            StartTime = DateTime.UtcNow.AddDays(-7),
            IsAccepted = true
        });
        context.SaveChanges();
    }

    private static void SeedTraineeMeals(AppDbContext context, Guid traineeId, Guid? coachId)
    {
        if (context.Meals.Any(m => m.UserId == traineeId)) return;

        var ingredients = context.Ingredients.ToList();
        Ingredient? Find(string en) =>
            ingredients.FirstOrDefault(i => i.IngredientName.ContainsKey("en") && i.IngredientName["en"] == en);

        var oats        = Find("Oats");
        var banana      = Find("Banana");
        var yogurt      = Find("Greek Yogurt");
        var chicken     = Find("Chicken Breast");
        var rice        = Find("Brown Rice");
        var broccoli    = Find("Broccoli");
        var salmon      = Find("Salmon");
        var sweetPotato = Find("Sweet Potato");
        var almonds     = Find("Almonds");
        var eggs        = Find("Eggs");

        var breakfast = new Meal
        {
            MealName = new LangStr("Oatmeal Breakfast", "en"),
            MealDesc = new LangStr("Oats with banana and Greek yogurt", "en"),
            UserId = traineeId,
            CoachId = coachId,
        };
        var lunch = new Meal
        {
            MealName = new LangStr("Chicken & Rice", "en"),
            MealDesc = new LangStr("Lean protein with complex carbs and broccoli", "en"),
            UserId = traineeId,
            CoachId = coachId,
        };
        var dinner = new Meal
        {
            MealName = new LangStr("Salmon Dinner", "en"),
            MealDesc = new LangStr("Omega-3 rich dinner with sweet potato", "en"),
            UserId = traineeId,
            CoachId = coachId,
        };
        var snack = new Meal
        {
            MealName = new LangStr("Egg & Almond Snack", "en"),
            MealDesc = new LangStr("High-protein afternoon snack", "en"),
            UserId = traineeId,
            CoachId = coachId,
        };

        context.Meals.AddRange(breakfast, lunch, dinner, snack);
        context.SaveChanges();

        var links = new List<IngredientInMeal>();
        if (oats != null)        links.Add(new IngredientInMeal { MealId = breakfast.Id, IngredientId = oats.Id,        Amount = 80m });
        if (banana != null)      links.Add(new IngredientInMeal { MealId = breakfast.Id, IngredientId = banana.Id,      Amount = 100m });
        if (yogurt != null)      links.Add(new IngredientInMeal { MealId = breakfast.Id, IngredientId = yogurt.Id,      Amount = 150m });

        if (chicken != null)     links.Add(new IngredientInMeal { MealId = lunch.Id,     IngredientId = chicken.Id,     Amount = 200m });
        if (rice != null)        links.Add(new IngredientInMeal { MealId = lunch.Id,     IngredientId = rice.Id,        Amount = 150m });
        if (broccoli != null)    links.Add(new IngredientInMeal { MealId = lunch.Id,     IngredientId = broccoli.Id,    Amount = 100m });

        if (salmon != null)      links.Add(new IngredientInMeal { MealId = dinner.Id,    IngredientId = salmon.Id,      Amount = 150m });
        if (sweetPotato != null) links.Add(new IngredientInMeal { MealId = dinner.Id,    IngredientId = sweetPotato.Id, Amount = 200m });

        if (eggs != null)        links.Add(new IngredientInMeal { MealId = snack.Id,     IngredientId = eggs.Id,        Amount = 100m });
        if (almonds != null)     links.Add(new IngredientInMeal { MealId = snack.Id,     IngredientId = almonds.Id,     Amount = 30m });

        context.IngredientsInMeal.AddRange(links);
        context.SaveChanges();

        if (!context.MealPlans.Any(mp => mp.UserId == traineeId))
        {
            context.MealPlans.Add(new MealPlan
            {
                MealPlanName = new LangStr("Balanced Nutrition Plan", "en"),
                MealPlanDesc = new LangStr("A balanced meal plan for optimal performance", "en"),
                MealNutritionDesc = "Focus on lean proteins, complex carbs, and healthy fats. Eat 4-5 smaller meals per day and stay hydrated.",
                Since = DateTime.UtcNow.AddDays(-7).ToUniversalTime(),
                Until = null,
                DailyKcalTarget = 2500,
                DailyProteinTarget = 150,
                UserId = traineeId,
                CoachId = coachId,
            });
            context.SaveChanges();
        }
    }

    private static void SeedTraineeWorkouts(AppDbContext context, Guid traineeId, Guid? coachId)
    {
        if (context.Workouts.Any(w => w.UserId == traineeId)) return;

        var exercises = context.Exercises.ToList();
        Exercise? Find(string en) =>
            exercises.FirstOrDefault(e => e.ExerciseName.ContainsKey("en") && e.ExerciseName["en"] == en);

        var benchPress = Find("Bench Press");
        var ohp        = Find("Overhead Press");
        var squat      = Find("Squat");
        var deadlift   = Find("Deadlift");
        var pullUp     = Find("Pull-up");
        var row        = Find("Barbell Row");
        var lunges     = Find("Lunges");
        var plank      = Find("Plank");

        var pushDay = new Workout
        {
            WorkoutName = new LangStr("Push Day", "en"),
            WorkoutDesc = new LangStr("Chest, shoulders, and triceps", "en"),
            WorkoutType = "Strength",
            UserId = traineeId,
            CoachId = coachId,
        };
        var pullDay = new Workout
        {
            WorkoutName = new LangStr("Pull Day", "en"),
            WorkoutDesc = new LangStr("Back and biceps", "en"),
            WorkoutType = "Strength",
            UserId = traineeId,
            CoachId = coachId,
        };
        var legDay = new Workout
        {
            WorkoutName = new LangStr("Leg Day", "en"),
            WorkoutDesc = new LangStr("Quads, hamstrings, and glutes", "en"),
            WorkoutType = "Strength",
            UserId = traineeId,
            CoachId = coachId,
        };

        context.Workouts.AddRange(pushDay, pullDay, legDay);
        context.SaveChanges();

        var eiw = new List<ExerciseInWorkout>();
        if (benchPress != null) eiw.Add(new ExerciseInWorkout { WorkoutId = pushDay.Id, ExerciseId = benchPress.Id, Sets = 4, Reps = 8,  Weight = 80m });
        if (ohp        != null) eiw.Add(new ExerciseInWorkout { WorkoutId = pushDay.Id, ExerciseId = ohp.Id,        Sets = 3, Reps = 10, Weight = 50m });

        if (pullUp   != null) eiw.Add(new ExerciseInWorkout { WorkoutId = pullDay.Id, ExerciseId = pullUp.Id,   Sets = 4, Reps = 8,  Weight = 0m   });
        if (row      != null) eiw.Add(new ExerciseInWorkout { WorkoutId = pullDay.Id, ExerciseId = row.Id,      Sets = 3, Reps = 10, Weight = 60m  });
        if (deadlift != null) eiw.Add(new ExerciseInWorkout { WorkoutId = pullDay.Id, ExerciseId = deadlift.Id, Sets = 3, Reps = 5,  Weight = 100m });

        if (squat  != null) eiw.Add(new ExerciseInWorkout { WorkoutId = legDay.Id, ExerciseId = squat.Id,  Sets = 4, Reps = 8,  Weight = 90m });
        if (lunges != null) eiw.Add(new ExerciseInWorkout { WorkoutId = legDay.Id, ExerciseId = lunges.Id, Sets = 3, Reps = 12, Weight = 20m });
        if (plank  != null) eiw.Add(new ExerciseInWorkout { WorkoutId = legDay.Id, ExerciseId = plank.Id,  Sets = 3, Reps = 60, Weight = 0m  });

        context.ExercisesInWorkout.AddRange(eiw);
        context.SaveChanges();

        if (!context.WorkoutPlans.Any(wp => wp.UserId == traineeId))
        {
            context.WorkoutPlans.Add(new WorkoutPlan
            {
                WorkoutPlanName = new LangStr("PPL Program", "en"),
                WorkoutPlanDesc = new LangStr("Push/Pull/Legs 3-day split for strength and hypertrophy", "en"),
                Since = DateTime.UtcNow.AddDays(-7).ToUniversalTime(),
                Until = null,
                UserId = traineeId,
                CoachId = coachId,
            });
            context.SaveChanges();
        }
    }

    public static void SeedIdentity(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        foreach (var roleName in InitialData.Roles)
        {
            var role = roleManager.FindByNameAsync(roleName).Result;

            if (role != null) continue;

            role = new AppRole()
            {
                Name = roleName,
            };

            var result = roleManager.CreateAsync(role).Result;
            if (!result.Succeeded)
            {
                throw new ApplicationException("Role creation failed!");
            }
        }

        foreach (var userInfo in InitialData.Users)
        {
            var user = userManager.FindByEmailAsync(userInfo.email).Result;
            if (user == null)
            {
                user = new AppUser()
                {
                    Email = userInfo.email,
                    UserName = userInfo.email,
                    FirstName = userInfo.firstName,
                    LastName = userInfo.lastName,
                    EmailConfirmed = true
                };
                var result = userManager.CreateAsync(user, userInfo.password).Result;
                if (!result.Succeeded)
                {
                    throw new ApplicationException("User creation failed!");
                }
            }

            foreach (var role in userInfo.roles)
            {
                if (userManager.IsInRoleAsync(user, role).Result)
                {
                    Console.WriteLine($"User {user.UserName} already in role {role}");
                    continue;
                }

                var roleResult = userManager.AddToRoleAsync(user, role).Result;
                if (!roleResult.Succeeded)
                {
                    foreach (var error in roleResult.Errors)
                    {
                        Console.WriteLine(error.Description);
                    }
                }
                else
                {
                    Console.WriteLine($"User {user.UserName} added to role {role}");
                }
            }
        }
    }
}
