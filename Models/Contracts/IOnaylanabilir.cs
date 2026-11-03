using HastaneRandevuSistemi.Models.Enums;

namespace HastaneRandevuSistemi.Models.Contracts
{
    // Onay sürecinden geçen nesnelerin sözleşmesi:
    // Beklemede -> Onaylandi / Reddedildi / IptalEdildi, Onaylandi -> Tamamlandi / IptalEdildi
    public interface IOnaylanabilir
    {
        RandevuDurumu Durum { get; }
        bool AktifMi { get; }

        void Onayla();
        void Reddet(string neden);
        void IptalEt();
        void Tamamla();
    }
}
