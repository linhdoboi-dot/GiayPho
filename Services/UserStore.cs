using System.Security.Cryptography;
using System.Text.Json;
using GiayPho.Models;

namespace GiayPho.Services;

public sealed class UserStore
{
    private readonly string filePath;
    private readonly object sync = new();
    private List<AppUser> users;

    public UserStore(IWebHostEnvironment environment)
    {
        var directory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(directory);
        filePath = Path.Combine(directory, "users.json");
        users = Load();

        if (users.Count == 0)
        {
            users.Add(new AppUser
            {
                Email = "admin@giaypho.local",
                DisplayName = "Giày Phố Admin",
                PasswordHash = HashPassword("Admin@123"),
                Role = "Admin"
            });
            Save();
        }
    }

    public AppUser? FindByEmail(string email)
    {
        lock (sync)
        {
            return users.FirstOrDefault(user => user.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }

    public bool Add(AppUser user)
    {
        lock (sync)
        {
            if (users.Any(existing => existing.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                return false;

            users.Add(user);
            Save();
            return true;
        }
    }

    public static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public static bool VerifyPassword(string password, string encodedHash)
    {
        var parts = encodedHash.Split('.', 2);
        if (parts.Length != 2) return false;

        try
        {
            var salt = Convert.FromBase64String(parts[0]);
            var expected = Convert.FromBase64String(parts[1]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private List<AppUser> Load()
    {
        if (!File.Exists(filePath)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<AppUser>>(File.ReadAllText(filePath)) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }
}
