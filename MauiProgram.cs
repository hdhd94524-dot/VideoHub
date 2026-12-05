using CommunityToolkit.Maui;
using CommunityToolkit.Maui.MediaElement; // см. NamespaceShim.cs

namespace VideoHub;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkitMediaElement(enableForegroundService: false);

        return builder.Build();
    }
}
