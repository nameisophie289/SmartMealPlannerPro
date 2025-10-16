using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Domain; using SmartMealPlannerPro.Infrastructure; using SmartMealPlannerPro.Core;
namespace SmartMealPlannerPro.ViewModels;
public class ProfileViewModel
{
    readonly AppDbContext _db; readonly Planner _planner;
    public ProfileViewModel(AppDbContext db, Planner planner){ _db=db; _planner=planner; }
    public async System.Threading.Tasks.Task<UserProfile> GetAsync()=> await _db.Profiles.FirstAsync();
    public async System.Threading.Tasks.Task SaveAsync(UserProfile p){ _db.Profiles.Update(p); await _db.SaveChangesAsync(); }
    public int Target(UserProfile p)=>_planner.TargetCalories(p);
}
