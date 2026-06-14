using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Validators;
using FinansYonetim.Core.Entities;
using FinansYonetim.Core.Enums;
using FinansYonetim.DataAccess.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.Business.Services;

public class FaturaService : IFaturaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<FaturaKayitModel> _validator;

    public FaturaService(IUnitOfWork unitOfWork, IValidator<FaturaKayitModel> validator)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<IReadOnlyList<FaturaListModel>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Context.Faturalar.AsNoTracking().Include(x => x.Cari).Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.FaturaNo.ToLower().Contains(term) || x.Cari.Unvan.ToLower().Contains(term));
        }

        return await query
            .OrderByDescending(x => x.FaturaTarihi)
            .Select(x => new FaturaListModel
            {
                Id = x.Id,
                FaturaNo = x.FaturaNo,
                FaturaTip = x.FaturaTip,
                Durum = x.Durum,
                FaturaTarihi = x.FaturaTarihi,
                CariUnvan = x.Cari.Unvan,
                GenelToplam = x.GenelToplam,
                ParaBirimi = x.ParaBirimi
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<FaturaListModel> CreateAsync(FaturaKayitModel model, int userId, CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(model, cancellationToken);
        if (!validation.IsValid)
            throw new BusinessException(string.Join(Environment.NewLine, validation.Errors.Select(x => x.ErrorMessage)));

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var cari = await _unitOfWork.Repository<Cari>().GetByIdAsync(model.CariId, cancellationToken)
                ?? throw new BusinessException("Cari hesap bulunamadi.");

            Kasa? kasa = null;
            if (model.KasaId.HasValue)
            {
                kasa = await _unitOfWork.Repository<Kasa>().GetByIdAsync(model.KasaId.Value, cancellationToken)
                    ?? throw new BusinessException("Kasa hesabi bulunamadi.");
            }

            var faturaNo = await GenerateFaturaNoAsync(model.FaturaTip, cancellationToken);
            var kalemler = new List<FaturaKalem>();
            decimal araToplam = 0;
            decimal kdvToplam = 0;

            var sira = 1;
            foreach (var kalemModel in model.Kalemler)
            {
                var stok = await _unitOfWork.Repository<Stok>().GetByIdAsync(kalemModel.StokId, cancellationToken)
                    ?? throw new BusinessException($"Stok bulunamadi (Id: {kalemModel.StokId}).");

                if (model.FaturaTip == FaturaTip.Satis && stok.MevcutMiktar < kalemModel.Miktar)
                    throw new BusinessException($"{stok.Ad} icin yetersiz stok. Mevcut: {stok.MevcutMiktar}");

                var satirNet = kalemModel.Miktar * kalemModel.BirimFiyat;
                var kdvTutari = Math.Round(satirNet * stok.KdvOrani / 100m, 2);
                var satirToplami = satirNet + kdvTutari;

                kalemler.Add(new FaturaKalem
                {
                    StokId = stok.Id,
                    SiraNo = sira++,
                    Miktar = kalemModel.Miktar,
                    BirimFiyat = kalemModel.BirimFiyat,
                    KdvOrani = stok.KdvOrani,
                    KdvTutari = kdvTutari,
                    SatirToplami = satirToplami
                });

                araToplam += satirNet;
                kdvToplam += kdvTutari;

                var onceki = stok.MevcutMiktar;
                var degisim = model.FaturaTip == FaturaTip.Satis ? -kalemModel.Miktar : kalemModel.Miktar;
                stok.MevcutMiktar = onceki + degisim;
                _unitOfWork.Repository<Stok>().Update(stok);

                _unitOfWork.Repository<StokHareket>().Add(new StokHareket
                {
                    StokId = stok.Id,
                    Miktar = degisim,
                    OncekiMiktar = onceki,
                    SonrakiMiktar = stok.MevcutMiktar,
                    KaynakFaturaTip = model.FaturaTip,
                    Aciklama = $"{faturaNo} nolu fatura",
                    OlusturanKullaniciId = userId
                });
            }

            var genelToplam = araToplam + kdvToplam;
            var genelToplamTry = Math.Round(genelToplam * model.DovizKuru, 2);

            var fatura = new Fatura
            {
                CariId = cari.Id,
                FaturaNo = faturaNo,
                FaturaTip = model.FaturaTip,
                Durum = FaturaDurum.Onaylandi,
                FaturaTarihi = DateTime.UtcNow,
                ParaBirimi = model.ParaBirimi,
                DovizKuru = model.DovizKuru,
                AraToplam = araToplam,
                KdvToplam = kdvToplam,
                GenelToplam = genelToplam,
                GenelToplamTry = genelToplamTry,
                Aciklama = model.Aciklama,
                KasaId = kasa?.Id,
                OlusturanKullaniciId = userId,
                Kalemler = kalemler
            };

            if (model.FaturaTip == FaturaTip.Satis)
                cari.BorcBakiye += genelToplamTry;
            else
                cari.AlacakBakiye += genelToplamTry;

            _unitOfWork.Repository<Cari>().Update(cari);
            _unitOfWork.Repository<Fatura>().Add(fatura);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (kasa is not null)
            {
                var tutarTry = genelToplamTry;
                if (model.FaturaTip == FaturaTip.Satis)
                {
                    kasa.Bakiye += genelToplam;
                    _unitOfWork.Repository<KasaHareket>().Add(new KasaHareket
                    {
                        KasaId = kasa.Id,
                        CariId = cari.Id,
                        FaturaId = fatura.Id,
                        HareketTip = KasaHareketTip.Tahsilat,
                        Tutar = genelToplam,
                        ParaBirimi = model.ParaBirimi,
                        DovizKuru = model.DovizKuru,
                        TutarTry = tutarTry,
                        Aciklama = $"{faturaNo} tahsilat",
                        OlusturanKullaniciId = userId
                    });
                }
                else
                {
                    if (kasa.Bakiye < genelToplam)
                        throw new BusinessException("Kasada yeterli bakiye yok.");

                    kasa.Bakiye -= genelToplam;
                    _unitOfWork.Repository<KasaHareket>().Add(new KasaHareket
                    {
                        KasaId = kasa.Id,
                        CariId = cari.Id,
                        FaturaId = fatura.Id,
                        HareketTip = KasaHareketTip.Odeme,
                        Tutar = genelToplam,
                        ParaBirimi = model.ParaBirimi,
                        DovizKuru = model.DovizKuru,
                        TutarTry = tutarTry,
                        Aciklama = $"{faturaNo} odeme",
                        OlusturanKullaniciId = userId
                    });
                }

                _unitOfWork.Repository<Kasa>().Update(kasa);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return new FaturaListModel
            {
                Id = fatura.Id,
                FaturaNo = fatura.FaturaNo,
                FaturaTip = fatura.FaturaTip,
                Durum = fatura.Durum,
                FaturaTarihi = fatura.FaturaTarihi,
                CariUnvan = cari.Unvan,
                GenelToplam = fatura.GenelToplam,
                ParaBirimi = fatura.ParaBirimi
            };
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private async Task<string> GenerateFaturaNoAsync(FaturaTip tip, CancellationToken cancellationToken)
    {
        var prefix = tip == FaturaTip.Satis ? "SAT" : "ALS";
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var count = await _unitOfWork.Context.Faturalar
            .IgnoreQueryFilters()
            .CountAsync(x => x.FaturaNo.StartsWith($"{prefix}-{today}"), cancellationToken);

        return $"{prefix}-{today}-{(count + 1):D3}";
    }
}
