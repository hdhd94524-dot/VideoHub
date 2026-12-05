using System.Security.Cryptography;
using System.Text;

namespace VideoHub.Core;

public sealed class AuthService
{
    private const int Iterations = 210_000;
    private const int MaxFailures = 5;
    private static readonly TimeSpan LockTime = TimeSpan.FromSeconds(30);

    private readonly UserStore _store;
    private readonly Dictionary<string, (int Count, DateTime Until)> _failures = new(StringComparer.OrdinalIgnoreCase);

    public AuthService(UserStore store) => _store = store;

    public AuthResult Register(string? username, string? password, string? confirm)
    {
        username = (username ?? "").Trim();
        password ??= "";

        if (username.Length is < 3 or > 24)
            return AuthResult.Fail("Логин должен быть от 3 до 24 символов.");
        if (!username.All(c => char.IsLetterOrDigit(c) || c is '_' or '.' or '-'))
            return AuthResult.Fail("В логине можно использовать буквы, цифры, _ . -");
        if (password.Length < 8)
            return AuthResult.Fail("Пароль должен быть не короче 8 символов.");
        if (password != confirm)
            return AuthResult.Fail("Пароли не совпадают.");
        if (_store.Find(username) != null)
            return AuthResult.Fail("Такой логин уже занят.");

        var salt = RandomNumberGenerator.GetBytes(16);
        var user = new UserAccount
        {
            Username = username,
            Salt = Convert.ToBase64String(salt),
            Iterations = Iterations,
            PasswordHash = Convert.ToBase64String(Hash(password, salt, Iterations)),
        };
        _store.Add(user);
        return AuthResult.Success(user);
    }

    public AuthResult Login(string? username, string? password)
    {
        username = (username ?? "").Trim();
        password ??= "";

        if (_failures.TryGetValue(username, out var f) && f.Count >= MaxFailures && DateTime.UtcNow < f.Until)
        {
            var left = (int)Math.Ceiling((f.Until - DateTime.UtcNow).TotalSeconds);
            return AuthResult.Fail($"Слишком много попыток. Подождите {left} с.");
        }

        var user = _store.Find(username);
        // Для несуществующего логина всё равно считаем хэш, чтобы не выдавать наличие аккаунта по времени ответа.
        var salt = user != null ? Convert.FromBase64String(user.Salt) : new byte[16];
        var iter = user?.Iterations ?? Iterations;
        var actual = Hash(password, salt, iter);

        if (user != null && CryptographicOperations.FixedTimeEquals(actual, Convert.FromBase64String(user.PasswordHash)))
        {
            _failures.Remove(username);
            return AuthResult.Success(user);
        }

        var count = (_failures.TryGetValue(username, out var prev) ? prev.Count : 0) + 1;
        _failures[username] = (count, DateTime.UtcNow + LockTime);
        return AuthResult.Fail("Неверный логин или пароль.");
    }

    public UserAccount? GetUser(string? username) =>
        string.IsNullOrWhiteSpace(username) ? null : _store.Find(username);

    private static byte[] Hash(string password, byte[] salt, int iterations) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256, 32);
}
