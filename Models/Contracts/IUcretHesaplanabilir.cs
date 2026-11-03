namespace HastaneRandevuSistemi.Models.Contracts
{
    // Ücreti kendi kuralına göre hesaplanabilen nesneler
    public interface IUcretHesaplanabilir
    {
        decimal UcretHesapla();
    }
}
