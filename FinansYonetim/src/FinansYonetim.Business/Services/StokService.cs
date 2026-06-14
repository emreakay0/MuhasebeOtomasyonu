using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Validators;
using FinansYonetim.Core.Entities;
using FinansYonetim.DataAccess.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.Business.Services;

public class StokService : IStokService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<StokKayitModel> _validator;

    public StokService(IUnitOfWork unitOfWork, IValidator<StokKayitModel> validator)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<IReadOnlyList<StokModel>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Context.Stoklar.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Kod.ToLower().Contains(term) || x.Ad.ToLower().Contains(term));
        }

        return await query.OrderByDescending(x => x.Id)
            .Select(x => new StokModel
            {
                Id = x.Id, Kod = x.Kod, Ad = x.Ad, Birim = x.Birim,
                MevcutMiktar = x.MevcutMiktar, KritikStokSeviyesi = x.KritikStokSeviyesi,
                AlisFiyati = x.AlisFiyati, SatisFiyati = x.SatisFiyati, KdvOrani = x.KdvOrani
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<StokModel> CreateAsync(StokKayitModel model, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(model, cancellationToken);

        if (await _unitOfWork.Repository<Stok>().AnyAsync(x => x.Kod == model.Kod.Trim().ToUpperInvariant(), cancellationToken))
            throw new BusinessException("Bu stok kodu zaten kayitli.");

        var entity = BuildEntity(model);
        _unitOfWork.Repository<Stok>().Add(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task<StokModel> UpdateAsync(int id, StokKayitModel model, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(model, cancellationToken);

        var entity = await _unitOfWork.Repository<Stok>().GetByIdAsync(id, cancellationToken)
            ?? throw new BusinessException("Stok bulunamadi.");

        entity.Kod = model.Kod.Trim().ToUpperInvariant();
        entity.Ad = model.Ad.Trim();
        entity.Birim = model.Birim.Trim();
        entity.MevcutMiktar = model.MevcutMiktar;
        entity.KritikStokSeviyesi = model.KritikStokSeviyesi;
        entity.AlisFiyati = model.AlisFiyati;
        entity.SatisFiyati = model.SatisFiyati;
        entity.KdvOrani = model.KdvOrani;

        _unitOfWork.Repository<Stok>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    private async Task ValidateAsync(StokKayitModel model, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(model, cancellationToken);
        if (!validation.IsValid)
            throw new BusinessException(string.Join(Environment.NewLine, validation.Errors.Select(x => x.ErrorMessage)));
    }

    private static Stok BuildEntity(StokKayitModel model) => new()
    {
        Kod = model.Kod.Trim().ToUpperInvariant(),
        Ad = model.Ad.Trim(),
        Birim = model.Birim.Trim(),
        MevcutMiktar = model.MevcutMiktar,
        KritikStokSeviyesi = model.KritikStokSeviyesi,
        AlisFiyati = model.AlisFiyati,
        SatisFiyati = model.SatisFiyati,
        KdvOrani = model.KdvOrani
    };

    private static StokModel Map(Stok x) => new()
    {
        Id = x.Id, Kod = x.Kod, Ad = x.Ad, Birim = x.Birim,
        MevcutMiktar = x.MevcutMiktar, KritikStokSeviyesi = x.KritikStokSeviyesi,
        AlisFiyati = x.AlisFiyati, SatisFiyati = x.SatisFiyati, KdvOrani = x.KdvOrani
    };
}
