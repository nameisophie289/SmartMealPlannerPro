using SmartMealPlannerPro.ViewModels;
namespace SmartMealPlannerPro.Views;
public partial class ShoppingPage : ContentPage
{
    readonly ShoppingViewModel vm;
    public ShoppingPage(ShoppingViewModel vm){ InitializeComponent(); this.vm=vm; }
    protected override async void OnAppearing(){ base.OnAppearing(); var items=await vm.BuildAsync(); List.ItemsSource = items.Select(i=>$"{i.aisle}: {i.name}  {i.qty} {i.unit}").ToList(); }
    async void OnExport(object s, EventArgs e){ var items=await vm.BuildAsync(); var path=await vm.ExportCsvAsync(items); await DisplayAlert("Exported",$"Saved to: {path}","OK"); }
}
