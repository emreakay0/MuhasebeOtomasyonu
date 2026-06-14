using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Validators;
using FinansYonetim.Core.Entities;
using FinansYonetim.Core.Enums;
using FinansYonetim.DataAccess.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.Business.Services;

public class CariService : ICariService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CariKayitModel> _validator;

    public CariService(IUnitOfWork unitOfWork, IValidator<CariKayitModel> validator)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<IReadOnlyList<CariModel>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Context.Cariler.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Kod.ToLower().Contains(term) || x.Unvan.ToLower().Contains(term));
        }

        return await query.OrderByDescending(x => x.Id)
            .Select(x => new CariModel
            {
                Id = x.Id,
                Kod = x.Kod,
                Unvan = x.Unvan,
                VergiNo = x.VergiNo,
                CariTip = x.CariTip,
                ParaBirimi = x.ParaBirimi,
                BorcBakiye = x.BorcBakiye,
                AlacakBakiye = x.AlacakBakiye,
                RiskLimiti = x.RiskLimiti,
                Telefon = x.Telefon,
                IsActive = x.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CariModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<Cari>().GetByIdAsync(id, cancellationToken);
        return entity is null ? null : Map(entity);
    }

    public async Task<CariModel> CreateAsync(CariKayitModel model, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(model, cancellationToken);

        if (await _unitOfWork.Repository<Cari>().AnyAsync(x => x.Kod == model.Kod.Trim().ToUpperInvariant(), cancellationToken))
            throw new BusinessException("Bu cari kodu zaten kayitli.");

        var entity = BuildEntity(model);
        _unitOfWork.Repository<Cari>().Add(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task<CariModel> UpdateAsync(int id, CariKayitModel model, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(model, cancellationToken);

        var entity = await _unitOfWork.Repository<Cari>().GetByIdAsync(id, cancellationToken)
            ?? throw new BusinessException("Cari bulunamadi.");

        entity.Kod = model.Kod.Trim().ToUpperInvariant();
        entity.Unvan = model.Unvan.Trim();
        entity.VergiNo = model.VergiNo?.Trim();
        entity.CariTip = model.CariTip;
        entity.ParaBirimi = model.ParaBirimi;
        entity.RiskLimiti = model.RiskLimiti;
        entity.Telefon = model.Telefon?.Trim();

        _unitOfWork.Repository<Cari>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<Cari>().GetByIdAsync(id, cancellationToken)
            ?? throw new BusinessException("Cari bulunamadi.");

        _unitOfWork.Repository<Cari>().Remove(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CariEkstreSatirModel>> GetEkstreAsync(int cariId, CancellationToken cancellationToken = default)
    {
        var faturalar = await _unitOfWork.Context.Faturalar
            .AsNoTracking()
            .Where(x => x.CariId == cariId && !x.IsDeleted)
            .OrderBy(x => x.FaturaTarihi)
            .ToListAsync(cancellationToken);

        decimal bakiye = 0;
        var satirlar = new List<CariEkstreSatirModel>();

        foreach (var f in faturalar)
        {
            decimal borc = 0, alacak = 0;
            if (f.FaturaTip == FaturaTip.Satis)
            {
                borc = f.GenelToplamTry;
                bakiye += borc;
            }
            else
            {
                alacak = f.GenelToplamTry;
                bakiye -= alacak;
            }

            satirlar.Add(new CariEkstreSatirModel
            {
                Tarih = f.FaturaTarihi,
                Islem = f.FaturaTip.ToString(),
                Referans = f.FaturaNo,
                Borc = borc,
                Alacak = alacak,
                Bakiye = bakiye
            });
        }

        return satirlar;
    }

    private async Task ValidateAsync(CariKayitModel model, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(model, cancellationToken);
        if (!validation.IsValid)
            throw new BusinessException(string.Join(Environment.NewLine, validation.Errors.Select(x => x.ErrorMessage)));
    }

    private static Cari BuildEntity(CariKayitModel model) => new()
    {
        Kod = model.Kod.Trim().ToUpperInvariant(),
        Unvan = model.Unvan.Trim(),
        VergiNo = model.VergiNo?.Trim(),
        CariTip = model.CariTip,
        ParaBirimi = model.ParaBirimi,
        RiskLimiti = model.RiskLimiti,
        Telefon = model.Telefon?.Trim()
    };

    private static CariModel Map(Cari x) => new()
    {
        Id = x.Id,
        Kod = x.Kod,
        Unvan = x.Unvan,
        VergiNo = x.VergiNo,
        CariTip = x.CariTip,
        ParaBirimi = x.ParaBirimi,
        BorcBakiye = x.BorcBakiye,
        AlacakBakiye = x.AlacakBakiye,
        RiskLimiti = x.RiskLimiti,
        Telefon = x.Telefon,
        IsActive = x.IsActive
    };
}
