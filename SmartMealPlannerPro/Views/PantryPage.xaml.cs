using SmartMealPlannerPro.ViewModels; using SmartMealPlannerPro.Domain;
namespace SmartMealPlannerPro.Views;
public partial class PantryPage : ContentPage
{
    readonly PantryViewModel vm;
    public PantryPage(PantryViewModel vm){ InitializeComponent(); this.vm=vm; }
    protected override async void OnAppearing(){ base.OnAppearing(); List.ItemsSource=await vm.LoadAsync(); }
    async void OnAdd(object s, EventArgs e){ var name=await DisplayPromptAsync("Ingredient","Name:"); if(name==null) return; await vm.AddAsync(name); List.ItemsSource=await vm.LoadAsync(); }
    async void OnEdit(object s, EventArgs e){ if(List.SelectedItem is PantryItem p){ var v=await DisplayPromptAsync("Qty","Enter new quantity:", initialValue:p.Quantity.ToString(), keyboard:Keyboard.Numeric); if(v!=null && double.TryParse(v,out var q)){ await vm.UpdateQtyAsync(p.Id,q); List.ItemsSource=await vm.LoadAsync(); } } }
    async void OnDel(object s, EventArgs e){ if(List.SelectedItem is PantryItem p){ await vm.DeleteAsync(p.Id); List.ItemsSource=await vm.LoadAsync(); } }
}
