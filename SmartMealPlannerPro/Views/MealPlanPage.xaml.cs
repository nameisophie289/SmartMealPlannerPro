using SmartMealPlannerPro.ViewModels; using SmartMealPlannerPro.Domain;
namespace SmartMealPlannerPro.Views;
public partial class MealPlanPage : ContentPage
{
    readonly PlanViewModel vm;
    public MealPlanPage(PlanViewModel vm){ InitializeComponent(); this.vm=vm; }
    protected override async void OnAppearing(){ base.OnAppearing(); List.ItemsSource=await vm.LoadAsync(); }
    async void OnBuild(object s, EventArgs e){ await vm.BuildWeekAsync(); List.ItemsSource=await vm.LoadAsync(); }
    async void OnRemove(object s, EventArgs e){ if(List.SelectedItem is MealPlanEntry e1){ await vm.RemoveAsync(e1.Id); List.ItemsSource=await vm.LoadAsync(); } }
}
