namespace HastaneRandevuSistemi.Models.Contracts
{
    // Randevu alınabilen sağlık hizmetlerinin (muayene, laboratuvar, radyoloji) sözleşmesi
    public interface IHizmet : IKimlikli, IUcretHesaplanabilir
    {
        string Ad { get; }
        int SureDakika { get; }
        decimal Ucret { get; }
        string HizmetTuru { get; }
    }
}
