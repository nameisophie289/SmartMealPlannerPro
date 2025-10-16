using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Infrastructure; using SmartMealPlannerPro.Domain;
namespace SmartMealPlannerPro.ViewModels;
public class PantryViewModel
{
    readonly AppDbContext _db;
    public PantryViewModel(AppDbContext db){ _db=db; }
    public System.Threading.Tasks.Task<System.Collections.Generic.List<PantryItem>> LoadAsync()=> _db.Pantry.Include(p=>p.Ingredient).ToListAsync();
    public async System.Threading.Tasks.Task AddAsync(string name){ var ing = await _db.Ingredients.FirstOrDefaultAsync(x=>x.Name==name)?? new Ingredient{Name=name}; _db.Attach(ing); _db.Pantry.Add(new PantryItem{Ingredient=ing,Quantity=1,Unit=Unit.Count}); await _db.SaveChangesAsync(); }
    public async System.Threading.Tasks.Task UpdateQtyAsync(int id,double qty){ var p=await _db.Pantry.FindAsync(id); if(p!=null){ p.Quantity=qty; await _db.SaveChangesAsync(); } }
    public async System.Threading.Tasks.Task DeleteAsync(int id){ var p=await _db.Pantry.FindAsync(id); if(p!=null){ _db.Pantry.Remove(p); await _db.SaveChangesAsync(); } }
}
