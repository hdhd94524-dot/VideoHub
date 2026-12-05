using CommunityToolkit.Maui.Views;
using VideoHub.Core;

namespace VideoHub.Pages;

public partial class PlayerPage : ContentPage
{
    public PlayerPage(VideoItem video)
    {
        InitializeComponent();
        Title = video.Title;
        TitleLabel.Text = video.Title;

        Player.MediaFailed += (_, e) => MainThread.BeginInvokeOnMainThread(() =>
        {
            ErrorLabel.Text = "Не удалось воспроизвести видео: " + e.ErrorMessage;
            ErrorLabel.IsVisible = true;
        });

        // Source задаём последним, после подписки на события.
        Player.Source = video.IsLocal
            ? MediaSource.FromFile(video.Source)
            : MediaSource.FromUri(video.Source);
    }

    protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        base.OnNavigatedFrom(args);
        // Освобождаем плеер при выходе со страницы (рекомендация документации MediaElement).
        Player.Stop();
        Player.Handler?.DisconnectHandler();
    }
}
