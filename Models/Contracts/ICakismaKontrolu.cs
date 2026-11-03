namespace HastaneRandevuSistemi.Models.Contracts
{
    // Takvimde yer kaplayan ve başka bir zaman aralığıyla çakışıp çakışmadığı sorulabilen nesneler
    public interface ICakismaKontrolu
    {
        DateTime Baslangic { get; }
        DateTime Bitis { get; }

        bool CakisiyorMu(DateTime baslangic, DateTime bitis);
    }
}
