using FinansYonetim.Business.Helpers;
using FinansYonetim.Business.Models;
using FinansYonetim.Core.Entities;
using FinansYonetim.Core.Enums;
using FinansYonetim.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.Business.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardModel> GetAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var cariler = await _unitOfWork.Repository<Cari>().GetAllAsync(cancellationToken);
        var stoklar = await _unitOfWork.Repository<Stok>().GetAllAsync(cancellationToken);
        var kasalar = await _unitOfWork.Repository<Kasa>().GetAllAsync(cancellationToken);

        var aylikFaturalar = await _unitOfWork.Context.Faturalar
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.FaturaTarihi >= monthStart)
            .ToListAsync(cancellationToken);

        var aylikSatis = aylikFaturalar.Where(x => x.FaturaTip == FaturaTip.Satis).Sum(x => x.GenelToplamTry);
        var aylikAlis = aylikFaturalar.Where(x => x.FaturaTip == FaturaTip.Alis).Sum(x => x.GenelToplamTry);

        var sonFaturalar = await _unitOfWork.Context.Faturalar
            .AsNoTracking()
            .Include(x => x.Cari)
            .OrderByDescending(x => x.FaturaTarihi)
            .Take(8)
            .ToListAsync(cancellationToken);

        var grafik = new List<ChartPointModel>();
        var alisGrafik = new List<ChartPointModel>();
        for (var i = 5; i >= 0; i--)
        {
            var start = monthStart.AddMonths(-i);
            var end = start.AddMonths(1);
            var satisTutar = await _unitOfWork.Context.Faturalar
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.FaturaTip == FaturaTip.Satis && x.FaturaTarihi >= start && x.FaturaTarihi < end)
                .SumDecimalAsync(x => x.GenelToplamTry, cancellationToken);
            var alisTutar = await _unitOfWork.Context.Faturalar
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.FaturaTip == FaturaTip.Alis && x.FaturaTarihi >= start && x.FaturaTarihi < end)
                .SumDecimalAsync(x => x.GenelToplamTry, cancellationToken);

            grafik.Add(new ChartPointModel { Label = start.ToString("MMM"), Value = satisTutar });
            alisGrafik.Add(new ChartPointModel { Label = start.ToString("MMM"), Value = alisTutar });
        }

        var satisFaturalar = await _unitOfWork.Context.Faturalar
            .AsNoTracking()
            .Include(x => x.Cari)
            .Where(x => !x.IsDeleted && x.FaturaTip == FaturaTip.Satis)
            .ToListAsync(cancellationToken);

        var enCokSatan = satisFaturalar
            .GroupBy(x => new { x.CariId, x.Cari.Unvan })
            .Select(g => new ChartPointModel { Label = g.Key.Unvan, Value = g.Sum(x => x.GenelToplamTry) })
            .OrderByDescending(x => x.Value)
            .Take(5)
            .ToList();

        return new DashboardModel
        {
            CariSayisi = cariler.Count,
            StokSayisi = stoklar.Count,
            KritikStokSayisi = stoklar.Count(x => x.MevcutMiktar <= x.KritikStokSeviyesi),
            FaturaSayisi = await _unitOfWork.Context.Faturalar.CountAsync(x => !x.IsDeleted, cancellationToken),
            ToplamKasaBakiye = kasalar.Sum(x => x.Bakiye),
            ToplamAlacak = cariler.Sum(x => x.AlacakBakiye),
            ToplamBorc = cariler.Sum(x => x.BorcBakiye),
            AylikSatis = aylikSatis,
            AylikAlis = aylikAlis,
            NetKar = aylikSatis - aylikAlis,
            AylikSatisGrafik = grafik,
            AylikAlisGrafik = alisGrafik,
            EnCokSatanCariler = enCokSatan,
            SonFaturalar = sonFaturalar.Select(x => new FaturaListModel
            {
                Id = x.Id,
                FaturaNo = x.FaturaNo,
                FaturaTip = x.FaturaTip,
                Durum = x.Durum,
                FaturaTarihi = x.FaturaTarihi,
                CariUnvan = x.Cari.Unvan,
                GenelToplam = x.GenelToplam,
                ParaBirimi = x.ParaBirimi
            }).ToList(),
            KritikStoklar = stoklar
                .Where(x => x.MevcutMiktar <= x.KritikStokSeviyesi)
                .Select(x => new StokModel
                {
                    Id = x.Id, Kod = x.Kod, Ad = x.Ad, Birim = x.Birim,
                    MevcutMiktar = x.MevcutMiktar, KritikStokSeviyesi = x.KritikStokSeviyesi,
                    AlisFiyati = x.AlisFiyati, SatisFiyati = x.SatisFiyati, KdvOrani = x.KdvOrani
                }).Take(8).ToList()
        };
    }
}
