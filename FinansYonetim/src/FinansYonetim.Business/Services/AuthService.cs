using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Core.Entities;
using FinansYonetim.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinansYonetim.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UserSessionModel?> LoginAsync(string kullaniciAdi, string password, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.KullaniciAdi == kullaniciAdi.Trim() && x.IsActive, cancellationToken);

        if (user is null || user.PasswordHash != password)
            return null;

        var tracked = await _unitOfWork.Context.Users.FirstOrDefaultAsync(x => x.Id == user.Id, cancellationToken);
        if (tracked is not null)
        {
            tracked.LastLoginAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new UserSessionModel
        {
            UserId = user.Id,
            KullaniciAdi = user.KullaniciAdi,
            AdSoyad = user.AdSoyad,
            Rol = user.Rol
        };
    }
}
