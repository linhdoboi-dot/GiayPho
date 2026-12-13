using Microsoft.EntityFrameworkCore;

namespace GiayPho.Data;

public static class DatabaseInitializer
{
    public static void Initialize(GiayPhoDbContext db)
    {
        db.Database.EnsureCreated();
        using var stream = typeof(DatabaseInitializer).Assembly.GetManifestResourceStream("GiayPho.Database.Seed.sql")
            ?? throw new InvalidOperationException("The SQL Server seed script is missing.");
        using var reader = new StreamReader(stream);
        db.Database.ExecuteSqlRaw(reader.ReadToEnd());
    }
}
