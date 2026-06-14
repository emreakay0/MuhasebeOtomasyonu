using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Core.Entities;
using FinansYonetim.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.Business.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<UserModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Context.Users
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .Select(x => new UserModel
            {
                Id = x.Id,
                KullaniciAdi = x.KullaniciAdi,
                AdSoyad = x.AdSoyad,
                Email = x.Email,
                Rol = x.Rol,
                IsActive = x.IsActive,
                LastLoginAt = x.LastLoginAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<UserModel> CreateAsync(UserKayitModel model, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(model.KullaniciAdi) || string.IsNullOrWhiteSpace(model.Password))
            throw new BusinessException("Kullanici adi ve sifre zorunludur.");

        if (await _unitOfWork.Repository<AppUser>().AnyAsync(x => x.KullaniciAdi == model.KullaniciAdi.Trim(), cancellationToken))
            throw new BusinessException("Bu kullanici adi zaten kayitli.");

        var entity = new AppUser
        {
            KullaniciAdi = model.KullaniciAdi.Trim(),
            AdSoyad = model.AdSoyad.Trim(),
            Email = model.Email.Trim(),
            PasswordHash = model.Password,
            Rol = string.IsNullOrWhiteSpace(model.Rol) ? "Kullanici" : model.Rol.Trim()
        };

        _unitOfWork.Repository<AppUser>().Add(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserModel
        {
            Id = entity.Id,
            KullaniciAdi = entity.KullaniciAdi,
            AdSoyad = entity.AdSoyad,
            Email = entity.Email,
            Rol = entity.Rol,
            IsActive = entity.IsActive
        };
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<AppUser>().GetByIdAsync(id, cancellationToken)
            ?? throw new BusinessException("Kullanici bulunamadi.");

        entity.IsActive = isActive;
        _unitOfWork.Repository<AppUser>().Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
