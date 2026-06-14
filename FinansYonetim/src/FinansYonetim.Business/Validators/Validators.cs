using FinansYonetim.Business.Models;
using FluentValidation;

namespace FinansYonetim.Business.Validators;

public class CariKayitValidator : AbstractValidator<CariKayitModel>
{
    public CariKayitValidator()
    {
        RuleFor(x => x.Kod).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Unvan).NotEmpty().MaximumLength(250);
        RuleFor(x => x.VergiNo).MaximumLength(20);
        RuleFor(x => x.RiskLimiti).GreaterThanOrEqualTo(0);
    }
}

public class StokKayitValidator : AbstractValidator<StokKayitModel>
{
    public StokKayitValidator()
    {
        RuleFor(x => x.Kod).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Ad).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MevcutMiktar).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AlisFiyati).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SatisFiyati).GreaterThanOrEqualTo(0);
    }
}

public class FaturaKayitValidator : AbstractValidator<FaturaKayitModel>
{
    public FaturaKayitValidator()
    {
        RuleFor(x => x.CariId).GreaterThan(0);
        RuleFor(x => x.DovizKuru).GreaterThan(0);
        RuleFor(x => x.Kalemler).NotEmpty();
        RuleForEach(x => x.Kalemler).ChildRules(k =>
        {
            k.RuleFor(x => x.StokId).GreaterThan(0);
            k.RuleFor(x => x.Miktar).GreaterThan(0);
            k.RuleFor(x => x.BirimFiyat).GreaterThanOrEqualTo(0);
        });
    }
}
