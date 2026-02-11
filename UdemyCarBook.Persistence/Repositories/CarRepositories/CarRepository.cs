using Microsoft.EntityFrameworkCore;               // Include, ToList gibi EF Core fonksiyonları için
using UdemyCarBook.Application.Interfaces.CarInterfaces;
using UdemyCarBook.Domain.Entities;                // Car ve Brand entity’leri için
using UdemyCarBook.Persistence.Context;            // DbContext olan CarBookContext için

namespace UdemyCarBook.Persistence.Repositories.CarRepositories
{
    public class CarRepository : ICarRepository      // Bu sınıf ICarRepository interface'ini implemente ediyor
    {
        private readonly CarBookContext _context;   // Veritabanı bağlantısı için DbContext referansı

        public CarRepository(CarBookContext context)
        {
            // Constructor → dışarıdan gönderilen DbContext'i içerde kullanmak için alıyoruz
            _context = context;
        }

        public int GetCarCount()
        {
            var value=_context.Cars.Count(); // Cars tablosundaki toplam kayıt sayısını al
            return value;                   // Sayıyı geri döndür
        }

        // --------------------------------------------------
        // 1) Tüm araçları markalarıyla beraber getirir
        // --------------------------------------------------
        public List<Car> GetCarsListWithBrands()
        {
            // _context.Cars → Cars tablosuna erişir
            // Include(x => x.Brand) → Her Car'ın ilişkili olduğu Brand tablosunu da dahil eder
            // ToList() → SQL sorgusunu çalıştırır ve sonuçları liste olarak döner
            var values = _context.Cars
                                 .Include(x => x.Brand)  // Brand tablosu da getirilsin
                                 .ToList();              // Listeye dönüştür

            return values;  // Listeyi geri döndür
        }

        // --------------------------------------------------
        // 2) Son eklenen 5 aracı markalarıyla beraber getirir
        // --------------------------------------------------
        public List<Car> GetLast5CarsWithBrands()
        {
            // OrderByDescending → CarID'ye göre büyükten küçüğe sırala (en son eklenen en üste)
            // Take(5) → sıranın en üstündeki 5 kaydı al
            // Include → Brand bilgilerini de getir
            // ToList() → listeye dönüştür

            var values = _context.Cars
                                 .Include(x => x.Brand)     // Brand bilgisi dahil
                                 .OrderByDescending(x => x.CarID) // En yeni 5 araç
                                 .Take(5)                   // İlk 5'ini al
                                 .ToList();                 // Listeye dönüştür

            return values; // Sonuçları döndür
        }
       
    }
}
