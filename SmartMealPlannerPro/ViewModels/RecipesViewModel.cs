using SmartMealPlannerPro.Core; using SmartMealPlannerPro.Infrastructure; using Microsoft.EntityFrameworkCore;
namespace SmartMealPlannerPro.ViewModels;
public class RecipesViewModel
{
    readonly AppDbContext _db; readonly Planner _planner;
    public RecipesViewModel(AppDbContext db, Planner p){ _db=db; _planner=p; }
    public async System.Threading.Tasks.Task<System.Collections.Generic.List<(SmartMealPlannerPro.Domain.Recipe recipe,int have,int need,double score)>> SearchAsync(int maxMissing,string? dietTag)=> await _planner.RecommendAsync(maxMissing,dietTag);
}
