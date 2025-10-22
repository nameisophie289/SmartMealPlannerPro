using System.Collections.Generic;
using MealPlanner.WinForms.Domain;

namespace MealPlanner.WinForms.Services
{
    public interface IMealRepository
    {
        IEnumerable<Meal> GetAll();
        void SaveAll(IEnumerable<Meal> meals);
    }
}
