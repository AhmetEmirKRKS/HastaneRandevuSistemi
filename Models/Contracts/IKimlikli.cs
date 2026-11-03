namespace HastaneRandevuSistemi.Models.Contracts
{
    // Veritabanında kimlik numarası (Id) ile tanınan her nesnenin ortak sözleşmesi
    public interface IKimlikli
    {
        int Id { get; }
    }
}
