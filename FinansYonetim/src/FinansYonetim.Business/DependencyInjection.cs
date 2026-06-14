using FinansYonetim.Business.Helpers;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Services;
using FinansYonetim.Business.Validators;
using FinansYonetim.Core.Entities;
using FinansYonetim.Core.Enums;
using FinansYonetim.DataAccess.Context;
using FinansYonetim.DataAccess.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FinansYonetim.Business;

public class DbInitializer : IDbInitializer
{
    private readonly FinansDbContext _context;
    private int _defaultUserId = 1;

    public DbInitializer(FinansDbContext context)
    {
        _context = context;
    }

    public int DefaultUserId => _defaultUserId;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.EnsureCreatedAsync(cancellationToken);

        if (!await _context.Users.AnyAsync(cancellationToken))
            await SeedMasterDataAsync(cancellationToken);

        var admin = await _context.Users.OrderBy(x => x.Id).FirstAsync(cancellationToken);
        _defaultUserId = admin.Id;

        if (!await _context.Faturalar.AnyAsync(cancellationToken))
            await SeedDemoTransactionsAsync(admin.Id, cancellationToken);
    }

    private async Task SeedMasterDataAsync(CancellationToken cancellationToken)
    {
        var admin = new AppUser
        {
            KullaniciAdi = "admin",
            AdSoyad = "Sistem Yoneticisi",
            Email = "admin@finans.local",
            PasswordHash = "demo",
            Rol = "Admin",
            LastLoginAt = DateTime.UtcNow.AddHours(-2)
        };

        var muhasebe = new AppUser
        {
            KullaniciAdi = "muhasebe",
            AdSoyad = "Ayse Demir",
            Email = "ayse@finans.local",
            PasswordHash = "demo",
            Rol = "Muhasebe",
            LastLoginAt = DateTime.UtcNow.AddDays(-1)
        };

        _context.Users.AddRange(admin, muhasebe);

        _context.Cariler.AddRange(
            new Cari { Kod = "C001", Unvan = "ABC Ticaret Ltd.", CariTip = CariTip.Musteri, ParaBirimi = ParaBirimi.TRY, RiskLimiti = 50000, Telefon = "0532 111 2233", Email = "info@abc.com" },
            new Cari { Kod = "C002", Unvan = "XYZ Tedarik A.S.", CariTip = CariTip.Tedarikci, ParaBirimi = ParaBirimi.TRY, RiskLimiti = 100000, Telefon = "0533 444 5566" },
            new Cari { Kod = "C003", Unvan = "Mega Market A.S.", CariTip = CariTip.Musteri, ParaBirimi = ParaBirimi.TRY, RiskLimiti = 120000, Telefon = "0212 555 0101" },
            new Cari { Kod = "C004", Unvan = "Delta Insaat Ltd.", CariTip = CariTip.Musteri, ParaBirimi = ParaBirimi.TRY, RiskLimiti = 250000, Telefon = "0216 555 0202" },
            new Cari { Kod = "C005", Unvan = "Beta Lojistik", CariTip = CariTip.Musteri, ParaBirimi = ParaBirimi.TRY, RiskLimiti = 80000, Telefon = "0535 777 8899" },
            new Cari { Kod = "C006", Unvan = "Global Tech Tedarik", CariTip = CariTip.Tedarikci, ParaBirimi = ParaBirimi.TRY, RiskLimiti = 150000, Telefon = "0312 555 0303" }
        );

        _context.Stoklar.AddRange(
            new Stok { Kod = "S001", Ad = "Laptop Pro 15", Birim = "Adet", MevcutMiktar = 42, KritikStokSeviyesi = 8, AlisFiyati = 18000, SatisFiyati = 22000, KdvOrani = 20 },
            new Stok { Kod = "S002", Ad = "Mekanik Klavye", Birim = "Adet", MevcutMiktar = 156, KritikStokSeviyesi = 20, AlisFiyati = 350, SatisFiyati = 550, KdvOrani = 20 },
            new Stok { Kod = "S003", Ad = "27\" Monitor", Birim = "Adet", MevcutMiktar = 3, KritikStokSeviyesi = 5, AlisFiyati = 4500, SatisFiyati = 6200, KdvOrani = 20 },
            new Stok { Kod = "S004", Ad = "Yazici Cok Fonksiyonlu", Birim = "Adet", MevcutMiktar = 18, KritikStokSeviyesi = 4, AlisFiyati = 3200, SatisFiyati = 4100, KdvOrani = 20 },
            new Stok { Kod = "S005", Ad = "USB-C Hub", Birim = "Adet", MevcutMiktar = 2, KritikStokSeviyesi = 10, AlisFiyati = 280, SatisFiyati = 450, KdvOrani = 20 }
        );

        _context.Kasalar.AddRange(
            new Kasa { Kod = "K001", Ad = "Merkez Kasa", KasaTip = KasaTip.Nakit, ParaBirimi = ParaBirimi.TRY, Bakiye = 48500 },
            new Kasa { Kod = "K002", Ad = "Is Bankasi", KasaTip = KasaTip.Banka, ParaBirimi = ParaBirimi.TRY, Bakiye = 312000, BankaAdi = "Is Bankasi", Iban = "TR000000000000000000000001" }
        );

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedDemoTransactionsAsync(int userId, CancellationToken cancellationToken)
    {
        var musteriler = await _context.Cariler.Where(x => x.CariTip == CariTip.Musteri).OrderBy(x => x.Id).ToListAsync(cancellationToken);
        var tedarikciler = await _context.Cariler.Where(x => x.CariTip == CariTip.Tedarikci).OrderBy(x => x.Id).ToListAsync(cancellationToken);

        if (musteriler.Count == 0 || tedarikciler.Count == 0)
            return;

        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 10, 0, 0, DateTimeKind.Utc);

        // Son 6 ay icin gercekci satis / alis tutarlari
        var aylikSatis = new[] { 48200m, 61500m, 55800m, 72400m, 89300m, 104500m };
        var aylikAlis = new[] { 31800m, 36200m, 40100m, 38500m, 44200m, 51800m };

        var satisNo = 1;
        var alisNo = 1;

        for (var monthIndex = 0; monthIndex < 6; monthIndex++)
        {
            var ayBaslangic = monthStart.AddMonths(-(5 - monthIndex));
            var satisToplam = aylikSatis[monthIndex];
            var alisToplam = aylikAlis[monthIndex];

            var satisParcalari = SplitAmount(satisToplam, musteriler.Count);
            var alisParcalari = SplitAmount(alisToplam, tedarikciler.Count);

            for (var i = 0; i < musteriler.Count; i++)
            {
                if (satisParcalari[i] <= 0) continue;
                var gun = 3 + (i * 4) + (monthIndex * 2) % 20;
                _context.Faturalar.Add(CreateFatura(
                    musteriler[i].Id, userId, FaturaTip.Satis,
                    ayBaslangic.AddDays(Math.Min(gun, 25)),
                    satisParcalari[i], $"SF{ayBaslangic:yyyyMM}{satisNo++:D3}"));
            }

            for (var i = 0; i < tedarikciler.Count; i++)
            {
                if (alisParcalari[i] <= 0) continue;
                var gun = 5 + (i * 3) + monthIndex;
                _context.Faturalar.Add(CreateFatura(
                    tedarikciler[i].Id, userId, FaturaTip.Alis,
                    ayBaslangic.AddDays(Math.Min(gun, 26)),
                    alisParcalari[i], $"AF{ayBaslangic:yyyyMM}{alisNo++:D3}"));
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Cari bakiyelerini guncelle
        foreach (var cari in await _context.Cariler.ToListAsync(cancellationToken))
        {
            var satislar = await _context.Faturalar
                .Where(x => x.CariId == cari.Id && x.FaturaTip == FaturaTip.Satis && !x.IsDeleted)
                .SumDecimalAsync(x => x.GenelToplamTry, cancellationToken);
            var alislar = await _context.Faturalar
                .Where(x => x.CariId == cari.Id && x.FaturaTip == FaturaTip.Alis && !x.IsDeleted)
                .SumDecimalAsync(x => x.GenelToplamTry, cancellationToken);

            if (cari.CariTip == CariTip.Musteri)
            {
                cari.BorcBakiye = satislar;
                cari.AlacakBakiye = 0;
            }
            else
            {
                cari.AlacakBakiye = alislar;
                cari.BorcBakiye = 0;
            }
        }

        var kasalar = await _context.Kasalar.ToListAsync(cancellationToken);
        if (kasalar.Count >= 2)
        {
            kasalar[0].Bakiye = 48500;
            kasalar[1].Bakiye = 312000;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Fatura CreateFatura(int cariId, int userId, FaturaTip tip, DateTime tarih, decimal genelToplam, string faturaNo)
    {
        var araToplam = Math.Round(genelToplam / 1.2m, 2);
        var kdvToplam = genelToplam - araToplam;

        return new Fatura
        {
            CariId = cariId,
            OlusturanKullaniciId = userId,
            FaturaNo = faturaNo,
            FaturaTip = tip,
            Durum = FaturaDurum.Onaylandi,
            FaturaTarihi = tarih,
            VadeTarihi = tarih.AddDays(30),
            ParaBirimi = ParaBirimi.TRY,
            DovizKuru = 1,
            AraToplam = araToplam,
            KdvToplam = kdvToplam,
            GenelToplam = genelToplam,
            GenelToplamTry = genelToplam,
            Aciklama = tip == FaturaTip.Satis ? "Demo satis faturasi" : "Demo alis faturasi"
        };
    }

    private static decimal[] SplitAmount(decimal total, int parts)
    {
        if (parts <= 0) return Array.Empty<decimal>();
        var baseShare = Math.Round(total / parts, 0);
        var result = Enumerable.Repeat(baseShare, parts).ToArray();
        var diff = total - result.Sum();
        result[^1] += diff;
        return result;
    }
}

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICariService, CariService>();
        services.AddScoped<IStokService, StokService>();
        services.AddScoped<IKasaService, KasaService>();
        services.AddScoped<IFaturaService, FaturaService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IDbInitializer, DbInitializer>();

        services.AddScoped<IValidator<CariKayitModel>, CariKayitValidator>();
        services.AddScoped<IValidator<StokKayitModel>, StokKayitValidator>();
        services.AddScoped<IValidator<FaturaKayitModel>, FaturaKayitValidator>();

        return services;
    }
}
