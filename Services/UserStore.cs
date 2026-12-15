using System.Security.Cryptography;
using System.Text.Json;
using GiayPho.Data;
using GiayPho.Models;
using Microsoft.EntityFrameworkCore;

namespace GiayPho.Services;

public sealed class UserStore(IDbContextFactory<GiayPhoDbContext> contextFactory)
{
    public void Initialize(string contentRootPath)
    {
        using var db = contextFactory.CreateDbContext();
        var legacyPath = Path.Combine(contentRootPath, "App_Data", "users.json");
        ImportLegacyUsers(db, legacyPath);

        EnsureDemoUser(db, "admin@giaypho.local", "Giày Phố Admin", "Admin@123", "Admin");
        EnsureDemoUser(db, "customer1@giaypho.local", "Khách hàng mẫu 1", "Customer@123", "User");
        EnsureDemoUser(db, "customer2@giaypho.local", "Khách hàng mẫu 2", "Customer@123", "User");
        db.SaveChanges();
    }

    public AppUser? FindByEmail(string email)
    {
        using var db = contextFactory.CreateDbContext();
        var account = db.Accounts.AsNoTracking().SingleOrDefault(item => item.Email == email.Trim());
        return account is null
            ? null
            : new AppUser
            {
                Email = account.Email,
                DisplayName = account.DisplayName,
                PasswordHash = account.PasswordHash,
                Role = account.Role
            };
    }

    public bool Add(AppUser user)
    {
        using var db = contextFactory.CreateDbContext();
        if (db.Accounts.Any(item => item.Email == user.Email.Trim())) return false;
        db.Accounts.Add(new AccountEntity
        {
            Email = user.Email.Trim(),
            DisplayName = user.DisplayName.Trim(),
            PasswordHash = user.PasswordHash,
            Role = user.Role
        });
        try
        {
            db.SaveChanges();
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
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

    private static void ImportLegacyUsers(GiayPhoDbContext db, string filePath)
    {
        if (db.Accounts.Any() || !File.Exists(filePath)) return;

        List<AppUser> legacyUsers;
        try
        {
            legacyUsers = JsonSerializer.Deserialize<List<AppUser>>(File.ReadAllText(filePath)) ?? [];
        }
        catch (JsonException)
        {
            return;
        }

        db.Accounts.AddRange(legacyUsers.Where(user =>
                !string.IsNullOrWhiteSpace(user.Email) &&
                !string.IsNullOrWhiteSpace(user.DisplayName) &&
                !string.IsNullOrWhiteSpace(user.PasswordHash) &&
                user.Role is "Admin" or "User")
            .Select(user => new AccountEntity
            {
                Email = user.Email.Trim(),
                DisplayName = user.DisplayName.Trim(),
                PasswordHash = user.PasswordHash,
                Role = user.Role
            }));
        db.SaveChanges();
    }

    private static void EnsureDemoUser(GiayPhoDbContext db, string email, string displayName, string password, string role)
    {
        if (db.Accounts.Any(account => account.Email == email)) return;
        db.Accounts.Add(new AccountEntity
        {
            Email = email,
            DisplayName = displayName,
            PasswordHash = HashPassword(password),
            Role = role
        });
    }
}
