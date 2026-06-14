using FinansYonetim.DataAccess.Context;
using FinansYonetim.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FinansYonetim.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string? connectionString = null)
    {
        var conn = connectionString ?? DbContextFactory.DefaultConnectionString;

        services.AddDbContext<FinansDbContext>(options =>
            options.UseSqlite(conn));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
