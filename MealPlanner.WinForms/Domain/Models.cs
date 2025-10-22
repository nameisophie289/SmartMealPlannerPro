using System;
using System.Collections.Generic;

namespace MealPlanner.WinForms.Domain
{
    public enum Gender { Male, Female, Other }
    public enum ActivityLevel { Sedentary, Light, Moderate, Active, VeryActive }
    public enum Goal { Maintain, LoseWeight, GainWeight }
    public enum MealType { Breakfast, Lunch, Dinner, Snack }

    public record UserProfile(
        string Name,
        int Age,
        double HeightCm,
        double WeightKg,
        Gender Gender,
        ActivityLevel Activity,
        bool GoesToGym,
        Goal Goal);

    public record Macro(int ProteinG, int CarbsG, int FatG)
    {
        public int Calories => ProteinG * 4 + CarbsG * 4 + FatG * 9;
    }

    public class Meal
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public MealType Type { get; set; }
        public Macro Macro { get; set; } = new Macro(0,0,0);
        public bool HighProtein { get; set; }
        public string? Ingredients { get; set; }
        public string? Instructions { get; set; }
        public override string ToString() => $"{Name} ({Macro.Calories} kcal)";
    }

    public class DailyPlan
    {
        public DateOnly Date { get; set; }
        public List<Meal> Meals { get; set; } = new();
        public int TotalCalories => System.Linq.Enumerable.Sum(Meals, m => m.Macro.Calories);
    }

    public class WeeklyPlan
    {
        public List<DailyPlan> Days { get; set; } = new();
    }
}
