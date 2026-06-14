using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Validators;
using FinansYonetim.Core.Entities;
using FinansYonetim.Core.Enums;
using FinansYonetim.DataAccess.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.Business.Services;

public class KasaService : IKasaService
{
    private readonly IUnitOfWork _unitOfWork;

    public KasaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<KasaModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _unitOfWork.Repository<Kasa>().GetAllAsync(cancellationToken);
        return list.Select(x => new KasaModel
        {
            Id = x.Id, Kod = x.Kod, Ad = x.Ad, KasaTip = x.KasaTip,
            ParaBirimi = x.ParaBirimi, Bakiye = x.Bakiye, BankaAdi = x.BankaAdi
        }).ToList();
    }

    public async Task<IReadOnlyList<KasaHareketModel>> GetHareketlerAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Context.KasaHareketleri
            .AsNoTracking()
            .Include(x => x.Kasa)
            .Include(x => x.Cari)
            .OrderByDescending(x => x.IslemTarihi)
            .Take(100)
            .Select(x => new KasaHareketModel
            {
                Id = x.Id,
                IslemTarihi = x.IslemTarihi,
                KasaAd = x.Kasa.Ad,
                CariUnvan = x.Cari != null ? x.Cari.Unvan : null,
                HareketTip = x.HareketTip.ToString(),
                Tutar = x.Tutar,
                TutarTry = x.TutarTry,
                Aciklama = x.Aciklama
            })
            .ToListAsync(cancellationToken);
    }

    public async Task VirmanAsync(VirmanModel model, int userId, CancellationToken cancellationToken = default)
    {
        if (model.KaynakKasaId == model.HedefKasaId)
            throw new BusinessException("Kaynak ve hedef kasa ayni olamaz.");

        if (model.Tutar <= 0)
            throw new BusinessException("Tutar sifirdan buyuk olmali.");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var kaynak = await _unitOfWork.Repository<Kasa>().GetByIdAsync(model.KaynakKasaId, cancellationToken)
                ?? throw new BusinessException("Kaynak kasa bulunamadi.");
            var hedef = await _unitOfWork.Repository<Kasa>().GetByIdAsync(model.HedefKasaId, cancellationToken)
                ?? throw new BusinessException("Hedef kasa bulunamadi.");

            if (kaynak.Bakiye < model.Tutar)
                throw new BusinessException("Kaynak kasada yeterli bakiye yok.");

            var grupId = Guid.NewGuid();
            kaynak.Bakiye -= model.Tutar;
            hedef.Bakiye += model.Tutar;

            _unitOfWork.Repository<KasaHareket>().Add(new KasaHareket
            {
                KasaId = kaynak.Id,
                HareketTip = KasaHareketTip.VirmanCikis,
                Tutar = model.Tutar,
                TutarTry = model.Tutar,
                Aciklama = model.Aciklama ?? "Kasalar arasi virman",
                VirmanGrupId = grupId,
                OlusturanKullaniciId = userId
            });

            _unitOfWork.Repository<KasaHareket>().Add(new KasaHareket
            {
                KasaId = hedef.Id,
                HareketTip = KasaHareketTip.VirmanGiris,
                Tutar = model.Tutar,
                TutarTry = model.Tutar,
                Aciklama = model.Aciklama ?? "Kasalar arasi virman",
                VirmanGrupId = grupId,
                OlusturanKullaniciId = userId
            });

            _unitOfWork.Repository<Kasa>().Update(kaynak);
            _unitOfWork.Repository<Kasa>().Update(hedef);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
