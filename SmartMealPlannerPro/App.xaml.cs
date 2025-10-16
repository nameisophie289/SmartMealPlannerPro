namespace SmartMealPlannerPro;

public partial class App : Application 
{ 
    public App()
    { 
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);
        if (window != null)
        {
            window.Page = new AppShell();
        }
        return window;
    }
}