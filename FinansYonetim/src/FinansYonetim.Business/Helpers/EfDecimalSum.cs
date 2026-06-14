using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FinansYonetim.Business.Helpers;

/// <summary>
/// SQLite, EF Core uzerinden decimal Sum desteklemez; degerler once cekilip istemci tarafinda toplanir.
/// </summary>
public static class EfDecimalSum
{
    public static async Task<decimal> SumDecimalAsync<TSource>(
        this IQueryable<TSource> source,
        Expression<Func<TSource, decimal>> selector,
        CancellationToken cancellationToken = default)
    {
        var values = await source.Select(selector).ToListAsync(cancellationToken);
        return values.Sum();
    }

    public static async Task<decimal> SumDecimalAsync<TSource>(
        this IQueryable<TSource> source,
        Expression<Func<TSource, decimal?>> selector,
        CancellationToken cancellationToken = default)
    {
        var values = await source.Select(selector).ToListAsync(cancellationToken);
        return values.Sum(x => x ?? 0);
    }
}
