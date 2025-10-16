using SmartMealPlannerPro.ViewModels;
namespace SmartMealPlannerPro.Views;
public partial class DashboardPage : ContentPage
{
    readonly DashboardViewModel vm;
    public DashboardPage(DashboardViewModel vm){ InitializeComponent(); this.vm=vm; }
    protected override async void OnAppearing(){ base.OnAppearing(); Summary.Text=await vm.SummaryAsync(); }
    void OnPantry(object s, EventArgs e)=> Shell.Current.GoToAsync("//PantryPage");
}
