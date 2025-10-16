using SmartMealPlannerPro.ViewModels; using SmartMealPlannerPro.Domain;
namespace SmartMealPlannerPro.Views;
public partial class ProfilePage : ContentPage
{
    readonly ProfileViewModel vm;
    public ProfilePage(ProfileViewModel vm){ InitializeComponent(); this.vm=vm; }
    protected override async void OnAppearing(){ base.OnAppearing(); var p=await vm.GetAsync(); Age.Text=p.Age.ToString(); H.Text=p.HeightCm.ToString(); W.Text=p.WeightKg.ToString(); G.SelectedItem=p.Gender; Goal.SelectedItem=p.Goal.ToString(); Gym.IsToggled=p.GymMuscle; Bmi.Text=$"BMI: {p.BMI}"; Target.Text=$"Target: {vm.Target(p)} kcal/day"; }
    async void OnSave(object s, EventArgs e){ var p=await vm.GetAsync(); if(int.TryParse(Age.Text,out var a)) p.Age=a; if(double.TryParse(H.Text,out var h)) p.HeightCm=h; if(double.TryParse(W.Text,out var w)) p.WeightKg=w; p.Gender=(string?)G.SelectedItem??p.Gender; p.Goal=Enum.TryParse<Goal>((string?)Goal.SelectedItem, out var g)?g:p.Goal; p.GymMuscle=Gym.IsToggled; await vm.SaveAsync(p); await DisplayAlert("Saved","Profile updated","OK"); }
}
