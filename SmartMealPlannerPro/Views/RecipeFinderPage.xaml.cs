using SmartMealPlannerPro.ViewModels; using System.Text;
namespace SmartMealPlannerPro.Views;
public partial class RecipeFinderPage : ContentPage
{
    readonly RecipesViewModel vm;
    public RecipeFinderPage(RecipesViewModel vm){ InitializeComponent(); this.vm=vm; Results.SelectionChanged += (_, __)=> ShowDetails(); }
    async void OnFind(object s, EventArgs e){ string? diet = Diet.SelectedIndex==0? null : (string?)Diet.SelectedItem; Results.ItemsSource = await vm.SearchAsync((int)Miss.Value,diet); }
    void ShowDetails(){ /* Keep simple; details page could be added */ }
}
