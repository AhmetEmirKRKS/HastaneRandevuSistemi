using HastaneRandevuSistemi.Abstracts;

namespace HastaneRandevuSistemi.Interfaces
{
    // Hastalara randevu verebilen çalışanların (Doktor, SaglikPersoneli) sözleşmesi
    public interface IRandevuVerebilir
    {
        bool HizmetVerebilirMi(Hizmet hizmet);
        bool UygunMu(DateTime baslangic, DateTime bitis);
    }
}
