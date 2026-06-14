# Finans Yonetim — Muhasebe ve Finans Otomasyonu

Kurumsal katmanli mimari ile gelistirilen C# / .NET 8 muhasebe ve finans yonetim sistemi.

## Ozellikler

- **Dashboard** — cari/stok/kasa ozetleri, son faturalar, kritik stok uyarilari
- **Cari Hesaplar** — musteri/tedarikci ekleme, borc/alacak takibi
- **Stok** — urun karti, miktar ve fiyat yonetimi
- **Kasa / Banka** — hesap bakiyeleri
- **Fatura** — satis/alış faturasi; stok, cari ve kasa tek transaction ile guncellenir

## Mimari

```
FinansYonetim.sln
src/
  FinansYonetim.Core/          Entity, Enum
  FinansYonetim.DataAccess/    DbContext, Repository, UnitOfWork
  FinansYonetim.Business/      Servisler, FluentValidation
  FinansYonetim.UI/            WPF + MVVM arayuz
```

## Teknoloji

| Katman | Teknoloji |
|--------|-----------|
| UI | WPF, MVVM (CommunityToolkit.Mvvm), DI (Microsoft.Extensions.Hosting) |
| Business | FluentValidation, transaction'li fatura servisi |
| Data | EF Core 8, SQLite (yerel dosya), Repository + Unit of Work |

## Calistirma

1. `FinansYonetim.sln` dosyasini Visual Studio ile acin
2. **FinansYonetim.UI** → Baslangic Projesi Olarak Ayarla
3. F5

Ilk acilista veritabani otomatik olusturulur ve ornek cari, stok, kasa verileri yuklenir.

```powershell
dotnet run --project src/FinansYonetim.UI/FinansYonetim.UI.csproj
```

Hata alirsaniz:

```powershell
.\clean-build.ps1
```

## Fatura Ornegi

1. Sol menuden **Fatura** secin
2. Cari ve stok secip **Kalem Ekle** ile satir ekleyin
3. **Faturayi Kaydet** — stok duser/artar, cari borc/alacak ve kasa bakiyesi guncellenir

## Veritabani

Varsayilan: **SQLite** — ek kurulum gerektirmez.

Dosya konumu: `%LocalAppData%\FinansYonetim\finans.db`

Ilk acilista tablolar ve ornek veriler otomatik olusturulur.
