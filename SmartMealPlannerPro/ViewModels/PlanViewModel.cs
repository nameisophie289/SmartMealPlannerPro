using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Infrastructure; using SmartMealPlannerPro.Core; using SmartMealPlannerPro.Domain;
namespace SmartMealPlannerPro.ViewModels;
public class PlanViewModel
{
    readonly AppDbContext _db; readonly Planner _planner;
    public PlanViewModel(AppDbContext db, Planner p){ _db=db; _planner=p; }
    public System.Threading.Tasks.Task<System.Collections.Generic.List<MealPlanEntry>> LoadAsync()=> _db.MealPlan.Include(e=>e.Recipe).ToListAsync();
    public System.Threading.Tasks.Task BuildWeekAsync()=> _planner.BuildWeekAsync();
    public async System.Threading.Tasks.Task RemoveAsync(int id){ var e=await _db.MealPlan.FindAsync(id); if(e!=null){ _db.MealPlan.Remove(e); await _db.SaveChangesAsync(); } }
}
