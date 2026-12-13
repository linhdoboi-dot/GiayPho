using System.Security.Cryptography;
using System.Text.Json;
using GiayPho.Models;
using Microsoft.Data.Sqlite;

namespace GiayPho.Services;

public sealed class UserStore
{
    private readonly string connectionString;

    public UserStore(IWebHostEnvironment environment)
    {
        var directory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(directory);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(directory, "products.db"),
            ForeignKeys = true
        }.ToString();

        using var connection = Open();
        ImportLegacyUsers(connection, Path.Combine(directory, "users.json"));
        EnsureDemoUser(connection, "admin@giaypho.local", "Giày Phố Admin", "Admin@123", "Admin");
        EnsureDemoUser(connection, "customer1@giaypho.local", "Khách hàng mẫu 1", "Customer@123", "User");
        EnsureDemoUser(connection, "customer2@giaypho.local", "Khách hàng mẫu 2", "Customer@123", "User");
    }

    public AppUser? FindByEmail(string email)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Email, DisplayName, PasswordHash, Role FROM Accounts WHERE Email = $email;";
        command.Parameters.AddWithValue("$email", email.Trim());
        using var reader = command.ExecuteReader();
        return reader.Read()
            ? new AppUser
            {
                Email = reader.GetString(0),
                DisplayName = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                Role = reader.GetString(3)
            }
            : null;
    }

    public bool Add(AppUser user)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT OR IGNORE INTO Accounts (Email, DisplayName, PasswordHash, Role)
            VALUES ($email, $displayName, $passwordHash, $role);
            """;
        BindAccount(command, user);
        return command.ExecuteNonQuery() > 0;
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

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static void ImportLegacyUsers(SqliteConnection connection, string filePath)
    {
        using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM Accounts;";
        if (Convert.ToInt32(countCommand.ExecuteScalar()) > 0 || !File.Exists(filePath)) return;

        List<AppUser> legacyUsers;
        try
        {
            legacyUsers = JsonSerializer.Deserialize<List<AppUser>>(File.ReadAllText(filePath)) ?? [];
        }
        catch (JsonException)
        {
            return;
        }

        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT OR IGNORE INTO Accounts (Email, DisplayName, PasswordHash, Role)
            VALUES ($email, $displayName, $passwordHash, $role);
            """;
        command.Parameters.Add("$email", SqliteType.Text);
        command.Parameters.Add("$displayName", SqliteType.Text);
        command.Parameters.Add("$passwordHash", SqliteType.Text);
        command.Parameters.Add("$role", SqliteType.Text);
        foreach (var user in legacyUsers.Where(user =>
                     !string.IsNullOrWhiteSpace(user.Email) &&
                     !string.IsNullOrWhiteSpace(user.DisplayName) &&
                     !string.IsNullOrWhiteSpace(user.PasswordHash) &&
                     user.Role is "Admin" or "User"))
        {
            command.Parameters["$email"].Value = user.Email.Trim();
            command.Parameters["$displayName"].Value = user.DisplayName.Trim();
            command.Parameters["$passwordHash"].Value = user.PasswordHash;
            command.Parameters["$role"].Value = user.Role;
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    private static void EnsureDemoUser(SqliteConnection connection, string email, string displayName, string password, string role)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT OR IGNORE INTO Accounts (Email, DisplayName, PasswordHash, Role)
            VALUES ($email, $displayName, $passwordHash, $role);
            """;
        BindAccount(command, new AppUser
        {
            Email = email,
            DisplayName = displayName,
            PasswordHash = HashPassword(password),
            Role = role
        });
        command.ExecuteNonQuery();
    }

    private static void BindAccount(SqliteCommand command, AppUser user)
    {
        command.Parameters.AddWithValue("$email", user.Email.Trim());
        command.Parameters.AddWithValue("$displayName", user.DisplayName.Trim());
        command.Parameters.AddWithValue("$passwordHash", user.PasswordHash);
        command.Parameters.AddWithValue("$role", user.Role);
    }
}
