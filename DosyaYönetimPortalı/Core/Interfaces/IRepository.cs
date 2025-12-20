using System.Linq.Expressions;

namespace DosyaYonetimPortali.Core.Interfaces
{
    // T: Üzerinde çalışacağımız tablo (Folder, UploadedFile vs.)
    public interface IRepository<T> where T : class
    {
        // Tüm kayıtları getir
        IEnumerable<T> GetAll();

        // Şarta göre kayıtları getir (Örn: Sadece bana ait klasörler)
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);

        // Tek bir kayıt getir (ID'ye göre)
        T GetById(int id);

        // Ekleme
        void Add(T entity);

        // Silme
        void Remove(T entity);

        // Güncelleme
        void Update(T entity);

        // Değişiklikleri kaydet
        void Save();
    }
}