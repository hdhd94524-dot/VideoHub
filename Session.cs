using VideoHub.Core;

namespace VideoHub;

/// <summary>Текущий сеанс: кто вошёл и его библиотека видео. Имя пользователя запоминается до выхода.</summary>
public sealed class Session
{
    private const string PrefKey = "current_user";

    public static Session Current { get; } = new();

    public UserStore Store { get; }
    public AuthService Auth { get; }
    public UserAccount? User { get; private set; }
    public VideoLibrary? Library { get; private set; }

    private Session()
    {
        Store = new UserStore(FileSystem.AppDataDirectory);
        Auth = new AuthService(Store);

        var saved = Auth.GetUser(Preferences.Default.Get(PrefKey, ""));
        if (saved != null) SignIn(saved);
    }

    public void SignIn(UserAccount user)
    {
        User = user;
        Library = new VideoLibrary(user, Store);
        Preferences.Default.Set(PrefKey, user.Username);
    }

    public void SignOut()
    {
        User = null;
        Library = null;
        Preferences.Default.Remove(PrefKey);
    }
}
