namespace OjtTracker;

public class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(activationState!.Context.Services.GetRequiredService<MainPage>()) { Title = "OJT Tracker" };
}
