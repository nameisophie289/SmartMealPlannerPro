using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Domain; using SmartMealPlannerPro.Infrastructure;
namespace SmartMealPlannerPro.Core;
public class Planner
{
    readonly AppDbContext _db; readonly IRecommendationEngine _engine;
    public Planner(AppDbContext db, IRecommendationEngine engine){ _db=db; _engine=engine; }
    public int MaintenanceCalories(UserProfile p){ double s=p.Gender=="Female"?-161:5; double bmr=10*p.WeightKg+6.25*p.HeightCm-5*p.Age+s; return (int)System.Math.Round(bmr*1.4); }
    public int TargetCalories(UserProfile p){ int m=MaintenanceCalories(p); int t=p.Goal switch{Goal.Normal=>m,Goal.LoseWeight=>m-500,Goal.GainWeight=>m+500,_=>m}; if(p.GymMuscle) t+=200; return t; }
    public async System.Threading.Tasks.Task<System.Collections.Generic.List<(Recipe recipe,int have,int need,double score)>> RecommendAsync(int maxMissing,string? dietTag)
    { var prof=await _db.Profiles.FirstAsync(); var pantry=await _db.Pantry.Include(p=>p.Ingredient).ToListAsync(); var recipes=await _db.Recipes.Include(r=>r.Lines).ThenInclude(l=>l.Ingredient).ToListAsync(); return _engine.Rank(pantry,recipes,maxMissing,prof.GymMuscle,dietTag).OrderByDescending(x=>x.score).ToList(); }
    public async System.Threading.Tasks.Task BuildWeekAsync()
    { var prof=await _db.Profiles.FirstAsync(); var recipes=await _db.Recipes.ToListAsync(); int target=TargetCalories(prof)/3; var ordered=recipes.OrderBy(r=>System.Math.Abs(r.Calories-target)).ToList(); _db.MealPlan.RemoveRange(_db.MealPlan); for(int i=0;i<7;i++){ var d=System.DateTime.Today.AddDays(i); _db.MealPlan.AddRange( new MealPlanEntry{Day=d,MealType="Lunch",RecipeId=ordered[(i*2)%ordered.Count].Id}, new MealPlanEntry{Day=d,MealType="Dinner",RecipeId=ordered[(i*2+1)%ordered.Count].Id}); } await _db.SaveChangesAsync(); }
    public async System.Threading.Tasks.Task<System.Collections.Generic.IEnumerable<(string aisle,string name,double qty,Unit unit)>> BuildShoppingAsync()
    { var plan=await _db.MealPlan.Include(e=>e.Recipe).ThenInclude(r=>r.Lines).ThenInclude(l=>l.Ingredient).ToListAsync(); var pantry=await _db.Pantry.Include(p=>p.Ingredient).ToListAsync(); var needs=plan.SelectMany(e=>e.Recipe.Lines).GroupBy(l=>l.Ingredient.Name).Select(g=>(ing:g.First().Ingredient,qty:g.Sum(x=>x.Quantity),unit:g.First().Unit)); var stock=pantry.GroupBy(p=>p.Ingredient.Name).ToDictionary(g=>g.Key,g=>g.Sum(x=>x.Quantity)); var miss=needs.Select(n=>{stock.TryGetValue(n.ing.Name,out var have); var q=System.Math.Max(0,n.qty-have); return (n.ing.Aisle,n.ing.Name,q,n.unit);}).Where(x=>x.q>0); return miss; }
}
