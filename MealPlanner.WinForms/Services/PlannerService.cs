using System;
using System.Collections.Generic;
using System.Linq;
using MealPlanner.WinForms.Domain;

namespace MealPlanner.WinForms.Services
{
    public class PlannerService
    {
        private readonly Func<IEnumerable<Meal>> _getMeals;
        public PlannerService(Func<IEnumerable<Meal>> getMeals) { _getMeals = getMeals; }

        public WeeklyPlan BuildWeeklyPlan(UserProfile profile, Macro target)
        {
            var rnd = new Random();
            var meals = _getMeals().ToList();

            Queue<Meal> Q(MealType t)
            {
                var list = meals.Where(m => m.Type == t)
                                .OrderBy(_ => rnd.Next())
                                .ToList();
                if (profile.GoesToGym) list = list.OrderByDescending(m => m.HighProtein).ThenBy(_ => rnd.Next()).ToList();
                return new Queue<Meal>(list);
            }

            var qb = Q(MealType.Breakfast);
            var ql = Q(MealType.Lunch);
            var qd = Q(MealType.Dinner);
            var qs = Q(MealType.Snack);

            Meal Next(Queue<Meal> q, MealType t)
            {
                if (q.Count == 0) q = Q(t);
                var m = q.Dequeue();
                q.Enqueue(m);
                return m;
            }

            var plan = new WeeklyPlan { Days = new List<DailyPlan>() };
            for (int i=0;i<7;i++)
            {
                var day = new DailyPlan { Date = DateOnly.FromDateTime(DateTime.Today.AddDays(i)) };
                day.Meals.Add(Next(qb, MealType.Breakfast));
                day.Meals.Add(Next(ql, MealType.Lunch));
                day.Meals.Add(Next(qd, MealType.Dinner));
                day.Meals.Add(Next(qs, MealType.Snack));
                BalanceToTarget(day, target.Calories);
                plan.Days.Add(day);
            }
            return plan;
        }

        private void BalanceToTarget(DailyPlan day, int targetCalories)
        {
            int Diff() => day.TotalCalories - targetCalories;
            var rnd = new Random();
            for (int i=0; i<60 && Math.Abs(Diff())>100; i++)
            {
                var needHigher = Diff() < 0;
                int slot = day.Meals.FindIndex(m => m.Type==MealType.Snack);
                if (slot < 0) slot = day.Meals.FindIndex(m => m.Type==MealType.Dinner);
                if (slot < 0) break;
                var cur = day.Meals[slot];
                var pool = _getMeals().Where(m => m.Type==cur.Type);
                var candidate = needHigher ? pool.OrderBy(m=>m.Macro.Calories).LastOrDefault()
                                           : pool.OrderBy(m=>m.Macro.Calories).FirstOrDefault();
                if (candidate == null || candidate.Name == cur.Name) continue;
                var before = Math.Abs(Diff());
                day.Meals[slot] = candidate;
                if (Math.Abs(Diff()) >= before) day.Meals[slot] = cur;
            }
        }
    }
}
