using VideoHub.Pages;

namespace VideoHub;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Dark;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        Page start = Session.Current.User != null ? new HomePage() : new AuthPage();
        return new Window(new NavigationPage(start) { BarBackgroundColor = Color.FromArgb("#12121A"), BarTextColor = Colors.White })
        {
            Title = "VideoHub"
        };
    }
}
