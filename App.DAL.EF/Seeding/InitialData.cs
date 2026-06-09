namespace App.DAL.EF.Seeding;

public static class InitialData
{
    public static readonly string[] Roles = [
        "admin",
        "coach",
        "trainee"
    ];

    public static readonly (string email, string password, string firstName, string lastName, string[] roles)[] Users = [
        ("admin@fitness.ee", "Kala.12345", "Admin", "User", ["admin"]),
        ("coach@fitness.ee", "Kala.12345", "Coach", "Smith", ["coach"]),
        ("trainee@fitness.ee", "Kala.12345", "Trainee", "Jones", ["trainee"]),
    ];

    public static readonly (string nameEn, string nameEt, string type, string descEn)[] Exercises = [
        ("Bench Press", "Lamepressi", "Chest", "Classic chest exercise using a barbell"),
        ("Squat", "Kükk", "Legs", "Compound lower body exercise"),
        ("Deadlift", "Maatõmme", "Back", "Full body compound exercise"),
        ("Pull-up", "Lõuatõmme", "Back", "Upper body pulling exercise"),
        ("Overhead Press", "Ülapressi", "Shoulders", "Shoulder pressing movement"),
        ("Bicep Curl", "Biitsepsi kõverdumine", "Arms", "Isolation exercise for biceps"),
        ("Tricep Pushdown", "Triitsepsi surumistõmme", "Arms", "Isolation exercise for triceps"),
        ("Plank", "Plank", "Core", "Core stability exercise"),
        ("Lunges", "Astumised", "Legs", "Unilateral leg exercise"),
        ("Barbell Row", "Kangi sõudmine", "Back", "Compound back exercise"),
    ];

    public static readonly (string nameEn, string nameEt, decimal kcal, decimal protein, decimal fat, decimal carbs)[] Ingredients = [
        ("Chicken Breast", "Kanarinnatükk", 165m, 31m, 3.6m, 0m),
        ("Brown Rice", "Pruun riis", 216m, 5m, 1.8m, 45m),
        ("Broccoli", "Brokoli", 34m, 2.8m, 0.4m, 7m),
        ("Eggs", "Munad", 155m, 13m, 11m, 1.1m),
        ("Oats", "Kaer", 389m, 17m, 7m, 66m),
        ("Banana", "Banaan", 89m, 1.1m, 0.3m, 23m),
        ("Salmon", "Lõhe", 208m, 20m, 13m, 0m),
        ("Sweet Potato", "Maguskartul", 86m, 1.6m, 0.1m, 20m),
        ("Greek Yogurt", "Kreeka jogurt", 59m, 10m, 0.4m, 3.6m),
        ("Almonds", "Mandlid", 579m, 21m, 50m, 22m),
    ];
}
