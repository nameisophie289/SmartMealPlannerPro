using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Domain;
namespace SmartMealPlannerPro.Infrastructure;
public class AppDbContext : DbContext
{
    public DbSet<Ingredient> Ingredients=>Set<Ingredient>();
    public DbSet<PantryItem> Pantry=>Set<PantryItem>();
    public DbSet<Recipe> Recipes=>Set<Recipe>();
    public DbSet<RecipeLine> RecipeLines=>Set<RecipeLine>();
    public DbSet<UserProfile> Profiles=>Set<UserProfile>();
    public DbSet<MealPlanEntry> MealPlan=>Set<MealPlanEntry>();
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Ingredient>().HasIndex(i=>i.Name).IsUnique();
        b.Entity<RecipeLine>().HasOne(l=>l.Ingredient).WithMany().HasForeignKey(l=>l.IngredientId);
        b.Entity<PantryItem>().HasOne(p=>p.Ingredient).WithMany().HasForeignKey(p=>p.IngredientId);
        // Seed minimal demo data
        var ing = new[]{ new Ingredient{Id=1,Name="Rice",Aisle="Grains"}, new Ingredient{Id=2,Name="Chicken Breast",Aisle="Meat"}, new Ingredient{Id=3,Name="Tomato",Aisle="Produce"}, new Ingredient{Id=4,Name="Pasta",Aisle="Grains"}, new Ingredient{Id=5,Name="Egg",Aisle="Dairy"}, new Ingredient{Id=6,Name="Cheese",Aisle="Dairy"}, new Ingredient{Id=7,Name="Lettuce",Aisle="Produce"}, new Ingredient{Id=8,Name="Tuna (can)",Aisle="Canned"} };
        b.Entity<Ingredient>().HasData(ing);
        b.Entity<UserProfile>().HasData(new UserProfile{Id=1,Age=22,Gender="Male",Goal=Goal.Normal,HeightCm=170,WeightKg=65});
        b.Entity<Recipe>().HasData(
            new Recipe{Id=1,Title="Chicken Rice Bowl",Calories=650},
            new Recipe{Id=2,Title="Tomato Pasta",Calories=550,DietTag="Vegetarian"},
            new Recipe{Id=3,Title="Tuna Salad",Calories=420},
            new Recipe{Id=4,Title="Protein Omelette",Calories=480}
        );
        b.Entity<RecipeLine>().HasData(
            new RecipeLine{Id=1,RecipeId=1,IngredientId=1,Quantity=200,Unit=Unit.Grams},
            new RecipeLine{Id=2,RecipeId=1,IngredientId=2,Quantity=200,Unit=Unit.Grams},
            new RecipeLine{Id=3,RecipeId=1,IngredientId=3,Quantity=1,Unit=Unit.Count},
            new RecipeLine{Id=4,RecipeId=2,IngredientId=4,Quantity=120,Unit=Unit.Grams},
            new RecipeLine{Id=5,RecipeId=2,IngredientId=3,Quantity=2,Unit=Unit.Count},
            new RecipeLine{Id=6,RecipeId=2,IngredientId=6,Quantity=30,Unit=Unit.Grams},
            new RecipeLine{Id=7,RecipeId=3,IngredientId=8,Quantity=1,Unit=Unit.Packs},
            new RecipeLine{Id=8,RecipeId=3,IngredientId=7,Quantity=1,Unit=Unit.Count},
            new RecipeLine{Id=9,RecipeId=3,IngredientId=3,Quantity=1,Unit=Unit.Count},
            new RecipeLine{Id=10,RecipeId=4,IngredientId=5,Quantity=3,Unit=Unit.Count},
            new RecipeLine{Id=11,RecipeId=4,IngredientId=6,Quantity=20,Unit=Unit.Grams},
            new RecipeLine{Id=12,RecipeId=4,IngredientId=3,Quantity=1,Unit=Unit.Count}
        );
    }
}
