namespace VideoHub.Core;

public sealed class VideoItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = "";
    /// <summary>URL (http/https) или полный путь к файлу на устройстве.</summary>
    public string Source { get; set; } = "";
    public bool IsLocal { get; set; }
    public bool IsSample { get; set; }
    public DateTime AddedUtc { get; set; } = DateTime.UtcNow;
}

public sealed class UserAccount
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Salt { get; set; } = "";
    public int Iterations { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public List<VideoItem> Videos { get; set; } = new();
    public List<string> Favorites { get; set; } = new();
    public List<string> History { get; set; } = new();
}

public sealed record AuthResult(bool Ok, string? Error, UserAccount? User)
{
    public static AuthResult Success(UserAccount u) => new(true, null, u);
    public static AuthResult Fail(string error) => new(false, error, null);
}
