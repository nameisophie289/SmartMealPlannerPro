using SmartMealPlannerPro.Infrastructure; using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Core;
namespace SmartMealPlannerPro.ViewModels;
public class DashboardViewModel
{
    readonly AppDbContext _db; readonly Planner _planner;
    public DashboardViewModel(AppDbContext db, Planner p){ _db=db; _planner=p; }
    public async System.Threading.Tasks.Task<string> SummaryAsync(){ var prof=await _db.Profiles.FirstAsync(); var bmi=prof.BMI; var band=bmi<18.5?"Underweight":bmi<25?"Normal":bmi<30?"Overweight":"Obese"; return $"Goal: {prof.Goal}"+(prof.GymMuscle?" (Gym)":"")+$"\nBMI: {bmi} ({band})\nTarget: {_planner.TargetCalories(prof)} kcal/day"; }
}
