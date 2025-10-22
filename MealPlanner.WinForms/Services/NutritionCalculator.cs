using System;
using MealPlanner.WinForms.Domain;

namespace MealPlanner.WinForms.Services
{
    public class NutritionOptions
    {
        public double ProteinPerKg { get; set; } = 1.2;
        public double FatPercent { get; set; } = 0.25; // 25% of calories
    }

    public static class NutritionCalculator
    {
        public static double Bmr(UserProfile p)
            => p.Gender switch
            {
                Gender.Male => 10 * p.WeightKg + 6.25 * p.HeightCm - 5 * p.Age + 5,
                Gender.Female => 10 * p.WeightKg + 6.25 * p.HeightCm - 5 * p.Age - 161,
                _ => 10 * p.WeightKg + 6.25 * p.HeightCm - 5 * p.Age
            };

        public static double ActivityFactor(ActivityLevel level) => level switch
        {
            ActivityLevel.Sedentary => 1.2,
            ActivityLevel.Light => 1.375,
            ActivityLevel.Moderate => 1.55,
            ActivityLevel.Active => 1.725,
            ActivityLevel.VeryActive => 1.9,
            _ => 1.2
        };

        public static (int calories, Macro macro, double bmr, double tdee) Target(UserProfile p, NutritionOptions? opt = null)
        {
            opt ??= new NutritionOptions { ProteinPerKg = p.GoesToGym ? 1.8 : 1.2, FatPercent = 0.25 };

            var bmr = Bmr(p);
            var tdee = bmr * ActivityFactor(p.Activity);
            tdee = p.Goal switch
            {
                Goal.LoseWeight => tdee - 400,
                Goal.GainWeight => tdee + 300,
                _ => tdee
            };

            var calories = (int)Math.Round(tdee);
            var proteinG = (int)Math.Round(Math.Max(60, p.WeightKg * opt.ProteinPerKg));
            var proteinCal = proteinG * 4;
            var fatCal = (int)Math.Round(calories * opt.FatPercent);
            var carbsCal = Math.Max(0, calories - proteinCal - fatCal);

            var fatG = (int)Math.Round(fatCal / 9.0);
            var carbsG = (int)Math.Round(carbsCal / 4.0);
            return (calories, new Macro(proteinG, carbsG, fatG), bmr, tdee);
        }

        public static double Bmi(double weightKg, double heightCm)
        {
            var h = heightCm / 100.0;
            return weightKg / (h * h);
        }

        public static string BmiCategory(double bmi) => bmi switch
        {
            < 18.5 => "Underweight",
            < 25 => "Normal",
            < 30 => "Overweight",
            _ => "Obese"
        };
    }
}
