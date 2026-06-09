-- Seed entries for trainee@fitness.ee (idempotent)
DO $$
DECLARE
    trainee_id uuid;
    plan_id uuid;
    wplan_id uuid;
    m record;
    w record;
    p record;
    entry_id uuid;
    d int;
    hour int;
BEGIN
    SELECT "Id" INTO trainee_id FROM "AspNetUsers" WHERE "Email" = 'trainee@fitness.ee';
    IF trainee_id IS NULL THEN RAISE NOTICE 'trainee not found'; RETURN; END IF;

    SELECT "Id" INTO plan_id FROM "MealPlans" WHERE "UserId" = trainee_id AND "DeleteTime" IS NULL LIMIT 1;
    SELECT "Id" INTO wplan_id FROM "WorkoutPlans" WHERE "UserId" = trainee_id AND "DeleteTime" IS NULL LIMIT 1;

    -- Link workouts to workout plan
    IF wplan_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM "WorkoutPlanAndConfRelations" WHERE "WorkoutPlanId" = wplan_id) THEN
        d := 0;
        FOR w IN SELECT "Id" FROM "Workouts" WHERE "UserId" = trainee_id AND "DeleteTime" IS NULL ORDER BY "Id" LOOP
            INSERT INTO "WorkoutPlanAndConfRelations" ("Id", "WorkoutId", "WorkoutPlanId", "WorkoutPlanDate")
            VALUES (gen_random_uuid(), w."Id", wplan_id, (now() - ((7 - d * 2) || ' days')::interval));
            d := d + 1;
        END LOOP;
    END IF;

    -- Meal entries: last 7 days × all meals
    IF NOT EXISTS (SELECT 1 FROM "MealEntries" WHERE "UserId" = trainee_id) THEN
        FOR d IN 0..6 LOOP
            hour := 8;
            FOR m IN SELECT "Id" FROM "Meals" WHERE "UserId" = trainee_id AND "DeleteTime" IS NULL ORDER BY "Id" LOOP
                INSERT INTO "MealEntries" ("Id", "MealId", "MealPlanId", "UserId", "MealEntryDate")
                VALUES (gen_random_uuid(), m."Id", plan_id, trainee_id,
                        (date_trunc('day', now()) - (d || ' days')::interval + (hour || ' hours')::interval));
                IF hour = 8 THEN hour := 12;
                ELSIF hour = 12 THEN hour := 16;
                ELSIF hour = 16 THEN hour := 19;
                ELSE hour := hour + 2; END IF;
            END LOOP;
        END LOOP;
    END IF;

    -- Workout entries: every other day for 10 days, rotate workouts
    IF NOT EXISTS (SELECT 1 FROM "WorkoutEntries" WHERE "UserId" = trainee_id) THEN
        FOR d IN 0..4 LOOP
            SELECT "Id" INTO w FROM (
                SELECT "Id", row_number() OVER (ORDER BY "Id") - 1 AS rn
                FROM "Workouts" WHERE "UserId" = trainee_id AND "DeleteTime" IS NULL
            ) sub WHERE rn = d % (SELECT COUNT(*) FROM "Workouts" WHERE "UserId" = trainee_id AND "DeleteTime" IS NULL);

            entry_id := gen_random_uuid();
            INSERT INTO "WorkoutEntries" ("Id", "WorkoutId", "UserId", "Since", "Notes")
            VALUES (entry_id, w."Id", trainee_id,
                    (date_trunc('day', now()) - ((d * 2) || ' days')::interval + interval '17 hours'),
                    CASE WHEN d = 0 THEN 'Felt strong today' ELSE NULL END);

            FOR p IN SELECT "ExerciseId", "Sets", "Reps", "Weight"
                     FROM "ExercisesInWorkout"
                     WHERE "WorkoutId" = w."Id" AND "DeleteTime" IS NULL LOOP
                INSERT INTO "WorkoutEntrySets" ("Id", "WorkoutEntryId", "ExerciseId", "Sets", "Reps", "Weight", "ValueUnit")
                VALUES (gen_random_uuid(), entry_id, p."ExerciseId", p."Sets", p."Reps", p."Weight", 'kg');
            END LOOP;
        END LOOP;
    END IF;

    -- Health entries: last 14 days
    IF NOT EXISTS (SELECT 1 FROM "HealthEntries" WHERE "UserId" = trainee_id) THEN
        FOR d IN 0..13 LOOP
            INSERT INTO "HealthEntries" ("Id", "UserId", "Since", "BodyWeightKg", "HoursOfSleep", "RestingHeartRate", "FeelingOrGoal")
            VALUES (gen_random_uuid(), trainee_id,
                    (date_trunc('day', now()) - (d || ' days')::interval + interval '7 hours'),
                    82.5 - d * 0.05,
                    6.5 + (d % 5) * 0.4,
                    58 + (d % 8),
                    CASE d % 3 WHEN 0 THEN 'Energized' WHEN 1 THEN 'Tired' ELSE 'Normal' END);
        END LOOP;
    END IF;

    RAISE NOTICE 'Done.';
END $$;

SELECT 'meal_entries' AS t, COUNT(*) FROM "MealEntries"
UNION ALL SELECT 'workout_entries', COUNT(*) FROM "WorkoutEntries"
UNION ALL SELECT 'workout_entry_sets', COUNT(*) FROM "WorkoutEntrySets"
UNION ALL SELECT 'health_entries', COUNT(*) FROM "HealthEntries"
UNION ALL SELECT 'workout_plan_rels', COUNT(*) FROM "WorkoutPlanAndConfRelations";
