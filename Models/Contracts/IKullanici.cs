using HastaneRandevuSistemi.Models.Enums;

namespace HastaneRandevuSistemi.Models.Contracts
{
    // Sisteme giriş yapabilen her kullanıcının (Hasta, Yonetici, Doktor, SaglikPersoneli) sözleşmesi
    public interface IKullanici : IKimlikli
    {
        string Ad { get; }
        string Soyad { get; }
        string Email { get; }
        KullaniciRolu Rol { get; }
        string GorunenAd { get; }
    }
}
