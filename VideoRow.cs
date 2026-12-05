using VideoHub.Core;

namespace VideoHub.Pages;

public sealed class VideoRow
{
    public VideoRow(VideoItem video, bool isFavorite)
    {
        Video = video;
        FavText = isFavorite ? "★" : "☆";
    }

    public VideoItem Video { get; }
    public string Title => Video.Title;
    public string FavText { get; }
    public bool CanDelete => !Video.IsSample;
    public string Subtitle => Video.IsSample ? "Пример" : Video.IsLocal ? "Файл на устройстве" : "Ссылка";
}
