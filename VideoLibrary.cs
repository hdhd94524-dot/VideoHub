namespace VideoHub.Core;

/// <summary>Каталог видео текущего пользователя: общие примеры + свои ролики, избранное, история.</summary>
public sealed class VideoLibrary
{
    private const string Bucket = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/";

    public static readonly IReadOnlyList<VideoItem> Samples = new[]
    {
        Sample("sample-bbb",     "Big Buck Bunny",   "BigBuckBunny.mp4"),
        Sample("sample-sintel",  "Sintel",           "Sintel.mp4"),
        Sample("sample-ed",      "Elephants Dream",  "ElephantsDream.mp4"),
        Sample("sample-tos",     "Tears of Steel",   "TearsOfSteel.mp4"),
        Sample("sample-blazes",  "For Bigger Blazes",  "ForBiggerBlazes.mp4"),
        Sample("sample-escapes", "For Bigger Escapes", "ForBiggerEscapes.mp4"),
    };

    private static VideoItem Sample(string id, string title, string file) =>
        new() { Id = id, Title = title, Source = Bucket + file, IsSample = true };

    private readonly UserAccount _user;
    private readonly UserStore _store;

    public VideoLibrary(UserAccount user, UserStore store)
    {
        _user = user;
        _store = store;
    }

    public IEnumerable<VideoItem> All() => Samples.Concat(_user.Videos.OrderByDescending(v => v.AddedUtc));

    public IEnumerable<VideoItem> Search(string? query, bool onlyFavorites)
    {
        var q = (query ?? "").Trim();
        return All().Where(v =>
            (!onlyFavorites || IsFavorite(v.Id)) &&
            (q.Length == 0 || v.Title.Contains(q, StringComparison.CurrentCultureIgnoreCase)));
    }

    public IEnumerable<VideoItem> RecentlyWatched() =>
        _user.History.Select(id => All().FirstOrDefault(v => v.Id == id)).OfType<VideoItem>();

    public (bool Ok, string? Error, VideoItem? Video) AddUrl(string? title, string? url)
    {
        url = (url ?? "").Trim();
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
            return (false, "Введите корректную ссылку, начинающуюся с http:// или https://", null);
        return Add(string.IsNullOrWhiteSpace(title) ? uri.Host + uri.AbsolutePath : title.Trim(), url, local: false);
    }

    public (bool Ok, string? Error, VideoItem? Video) AddLocal(string? title, string path)
    {
        if (!File.Exists(path)) return (false, "Файл не найден.", null);
        return Add(string.IsNullOrWhiteSpace(title) ? Path.GetFileNameWithoutExtension(path) : title.Trim(), path, local: true);
    }

    private (bool, string?, VideoItem?) Add(string title, string source, bool local)
    {
        var v = new VideoItem { Title = title, Source = source, IsLocal = local };
        _user.Videos.Add(v);
        _store.Save();
        return (true, null, v);
    }

    public void Remove(VideoItem video)
    {
        if (video.IsSample) return;
        _user.Videos.RemoveAll(v => v.Id == video.Id);
        _user.Favorites.Remove(video.Id);
        _user.History.Remove(video.Id);
        _store.Save();
    }

    public bool IsFavorite(string id) => _user.Favorites.Contains(id);

    public bool ToggleFavorite(string id)
    {
        var now = !_user.Favorites.Remove(id);
        if (now) _user.Favorites.Add(id);
        _store.Save();
        return now;
    }

    public void MarkWatched(string id)
    {
        _user.History.Remove(id);
        _user.History.Insert(0, id);
        if (_user.History.Count > 30) _user.History.RemoveRange(30, _user.History.Count - 30);
        _store.Save();
    }
}
