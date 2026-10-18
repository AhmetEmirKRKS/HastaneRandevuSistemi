using HastaneRandevuSistemi.Models.Enums;

namespace HastaneRandevuSistemi.Interfaces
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
