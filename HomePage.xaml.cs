using VideoHub.Core;

namespace VideoHub.Pages;

public partial class HomePage : ContentPage
{
    private enum Tab { All, Favorites, History }

    private Tab _tab = Tab.All;
    private VideoLibrary Lib => Session.Current.Library!;

    public HomePage()
    {
        InitializeComponent();
        UserLabel.Text = "👤 " + Session.Current.User!.Username;
        Refresh();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh(); // после просмотра обновляем «Историю»
    }

    private void Refresh()
    {
        var q = SearchBox.Text;
        IEnumerable<VideoItem> items = _tab switch
        {
            Tab.Favorites => Lib.Search(q, true),
            Tab.History => Lib.RecentlyWatched().Where(v =>
                string.IsNullOrWhiteSpace(q) || v.Title.Contains(q.Trim(), StringComparison.CurrentCultureIgnoreCase)),
            _ => Lib.Search(q, false),
        };
        VideoList.ItemsSource = items.Select(v => new VideoRow(v, Lib.IsFavorite(v.Id))).ToList();

        var on = Color.FromArgb("#7C4DFF");
        var off = Color.FromArgb("#2A2A3A");
        TabAll.BackgroundColor = _tab == Tab.All ? on : off;
        TabFav.BackgroundColor = _tab == Tab.Favorites ? on : off;
        TabHistory.BackgroundColor = _tab == Tab.History ? on : off;
    }

    private void OnTabAll(object? s, EventArgs e) { _tab = Tab.All; Refresh(); }
    private void OnTabFav(object? s, EventArgs e) { _tab = Tab.Favorites; Refresh(); }
    private void OnTabHistory(object? s, EventArgs e) { _tab = Tab.History; Refresh(); }
    private void OnSearchChanged(object? s, TextChangedEventArgs e) => Refresh();

    private async void OnSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not VideoRow row) return;
        VideoList.SelectedItem = null;
        Lib.MarkWatched(row.Video.Id);
        await Navigation.PushAsync(new PlayerPage(row.Video));
    }

    private void OnFav(object? sender, EventArgs e)
    {
        if (sender is BindableObject { BindingContext: VideoRow row })
        {
            Lib.ToggleFavorite(row.Video.Id);
            Refresh();
        }
    }

    private async void OnDelete(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: VideoRow row }) return;
        if (!await DisplayAlert("Удалить?", $"Убрать «{row.Title}» из вашей библиотеки?", "Удалить", "Отмена")) return;

        if (row.Video.IsLocal)
        {
            try { File.Delete(row.Video.Source); } catch { /* не критично */ }
        }
        Lib.Remove(row.Video);
        Refresh();
    }

    private async void OnAddLink(object? sender, EventArgs e)
    {
        var url = await DisplayPromptAsync("Добавить по ссылке", "Прямая ссылка на видеофайл (https://…)",
            "Далее", "Отмена", keyboard: Keyboard.Url);
        if (string.IsNullOrWhiteSpace(url)) return;

        var title = await DisplayPromptAsync("Название", "Как назвать ролик?", "Готово", "Отмена", placeholder: "необязательно");

        var result = Lib.AddUrl(title, url);
        if (!result.Ok) await DisplayAlert("Ошибка", result.Error, "OK");
        Refresh();
    }

    private async void OnAddFile(object? sender, EventArgs e)
    {
        try
        {
            var pick = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите видео",
                FileTypes = FilePickerFileType.Videos
            });
            if (pick == null) return;

            // Копируем в папку приложения: так файл останется доступен и после перезапуска.
            var dir = Path.Combine(FileSystem.AppDataDirectory, "videos", Session.Current.User!.Id);
            Directory.CreateDirectory(dir);
            var dest = Path.Combine(dir, Guid.NewGuid().ToString("N") + Path.GetExtension(pick.FileName));

            await using (var src = await pick.OpenReadAsync())
            await using (var dst = File.Create(dest))
                await src.CopyToAsync(dst);

            var result = Lib.AddLocal(Path.GetFileNameWithoutExtension(pick.FileName), dest);
            if (!result.Ok) await DisplayAlert("Ошибка", result.Error, "OK");
            Refresh();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Не удалось добавить файл", ex.Message, "OK");
        }
    }

    private void OnLogout(object? sender, EventArgs e)
    {
        Session.Current.SignOut();
        Application.Current!.Windows[0].Page = new NavigationPage(new AuthPage())
        {
            BarBackgroundColor = Color.FromArgb("#12121A"),
            BarTextColor = Colors.White
        };
    }
}
