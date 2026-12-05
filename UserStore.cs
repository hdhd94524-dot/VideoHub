using System.Text.Json;

namespace VideoHub.Core;

/// <summary>Хранит всех пользователей в одном JSON-файле (запись атомарная).</summary>
public sealed class UserStore
{
    private readonly string _path;
    private readonly object _lock = new();
    private List<UserAccount> _users = new();

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public UserStore(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _path = Path.Combine(dataDirectory, "users.json");
        Load();
    }

    private void Load()
    {
        lock (_lock)
        {
            try
            {
                if (File.Exists(_path))
                    _users = JsonSerializer.Deserialize<List<UserAccount>>(File.ReadAllText(_path)) ?? new();
            }
            catch (JsonException)
            {
                // Повреждённый файл не удаляем, а откладываем в сторону.
                File.Move(_path, _path + ".broken-" + DateTime.UtcNow.Ticks, true);
                _users = new();
            }
        }
    }

    public UserAccount? Find(string username)
    {
        lock (_lock)
            return _users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
    }

    public void Add(UserAccount user)
    {
        lock (_lock)
        {
            _users.Add(user);
            SaveUnsafe();
        }
    }

    public void Save()
    {
        lock (_lock) SaveUnsafe();
    }

    private void SaveUnsafe()
    {
        var tmp = _path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(_users, Json));
        File.Move(tmp, _path, true);
    }
}
