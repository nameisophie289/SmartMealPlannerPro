using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Infrastructure; using SmartMealPlannerPro.Core; using SmartMealPlannerPro.Views; using SmartMealPlannerPro.ViewModels;
namespace SmartMealPlannerPro;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var b = MauiApp.CreateBuilder(); b.UseMauiApp<App>();

        // EF Core SQLite
        var dbPath = System.IO.Path.Combine(FileSystem.AppDataDirectory, "app.db");
        b.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite($"Data Source={dbPath}"));

        // Core services
        b.Services.AddScoped<IRecommendationEngine, GreedyEngine>(); // swap to MacroBalancedEngine if you like
        b.Services.AddScoped<Planner>();

        // ViewModels & Pages
        b.Services.AddTransient<ProfileViewModel>(); b.Services.AddTransient<DashboardViewModel>(); b.Services.AddTransient<PantryViewModel>(); b.Services.AddTransient<RecipesViewModel>(); b.Services.AddTransient<PlanViewModel>(); b.Services.AddTransient<ShoppingViewModel>();
        b.Services.AddTransient<ProfilePage>(); b.Services.AddTransient<DashboardPage>(); b.Services.AddTransient<PantryPage>(); b.Services.AddTransient<RecipeFinderPage>(); b.Services.AddTransient<MealPlanPage>(); b.Services.AddTransient<ShoppingPage>();

        return b.Build();
    }
}
