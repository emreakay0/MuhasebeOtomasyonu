using FinansYonetim.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.DataAccess;

public static class DbContextFactory
{
    public static string DefaultConnectionString => BuildSqliteConnectionString();

    public static string BuildSqliteConnectionString()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FinansYonetim");

        Directory.CreateDirectory(folder);
        var dbPath = Path.Combine(folder, "finans.db");
        return $"Data Source={dbPath}";
    }

    public static DbContextOptions<FinansDbContext> CreateOptions(string? connectionString = null)
    {
        var builder = new DbContextOptionsBuilder<FinansDbContext>();
        builder.UseSqlite(connectionString ?? DefaultConnectionString);
        return builder.Options;
    }
}
