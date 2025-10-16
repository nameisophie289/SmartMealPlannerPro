using SmartMealPlannerPro.Domain; using System.Collections.Generic;
namespace SmartMealPlannerPro.Core;
public interface IRecommendationEngine { IEnumerable<(Recipe recipe,int have,int need,double score)> Rank(IEnumerable<PantryItem> pantry, IEnumerable<Recipe> recipes, int maxMissing, bool gym, string? dietTag); }
public class GreedyEngine : IRecommendationEngine
{
    public IEnumerable<(Recipe recipe,int have,int need,double score)> Rank(IEnumerable<PantryItem> pantry, IEnumerable<Recipe> recipes, int maxMissing, bool gym, string? dietTag)
    {
        var stock = pantry.GroupBy(p=>p.Ingredient.Name).ToDictionary(g=>g.Key,g=>g.Sum(x=>x.Quantity));
        foreach(var r in recipes.Where(r=>dietTag is null || r.DietTag==dietTag)){
            int have=r.Lines.Count(l=>stock.TryGetValue(l.Ingredient.Name,out var q) && q>=l.Quantity);
            int need=r.Lines.Count(l=>!stock.ContainsKey(l.Ingredient.Name) || stock[l.Ingredient.Name]<l.Quantity);
            if(need<=maxMissing){ double score=have - need*0.5; if(gym && (r.Title.Contains("Chicken")||r.Title.Contains("Omelette")||r.Title.Contains("Tuna"))) score+=0.6; yield return (r,have,need,score); }
        }
    }
}
public class MacroBalancedEngine : IRecommendationEngine
{
    public IEnumerable<(Recipe recipe,int have,int need,double score)> Rank(IEnumerable<PantryItem> pantry, IEnumerable<Recipe> recipes, int maxMissing, bool gym, string? dietTag)
    {
        // For demo: favor calories near 1/3 of target (assume 2200 base)
        int targetPerMeal=2200/3;
        var greedy = new GreedyEngine().Rank(pantry,recipes,maxMissing,gym,dietTag);
        return greedy.Select(t => (t.recipe, t.have, t.need, t.score - System.Math.Abs(t.recipe.Calories-targetPerMeal)/1000.0));
    }
}
public interface IShoppingListExporter { string ExportCsv(IEnumerable<(string aisle,string name,double qty,Unit unit)> items, string path); }
public class CsvShoppingListExporter : IShoppingListExporter
{
    public string ExportCsv(IEnumerable<(string aisle,string name,double qty,Unit unit)> items, string path)
    { var lines = new List<string>{ "Aisle,Ingredient,Quantity,Unit" }; lines.AddRange(items.Select(i=>$"{i.aisle},{i.name},{i.qty},{i.unit}")); System.IO.File.WriteAllLines(path, lines); return path; }
}
public class UserPreference<T>{ public required T Value {get;set;} public UserPreference(){} public UserPreference(T v){Value=v;} }
