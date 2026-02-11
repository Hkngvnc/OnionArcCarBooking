using Microsoft.EntityFrameworkCore;                           // Include, ThenInclude, ToList gibi EF Core fonksiyonları için
using UdemyCarBook.Application.Interfaces.CarPricingInterfaces;
using UdemyCarBook.Application.ViewModels;
using UdemyCarBook.Domain.Entities;                            // CarPricing, Car, Brand, Pricing entity’leri için
using UdemyCarBook.Persistence.Context;                        // DbContext olan CarBookContext için

namespace UdemyCarBook.Persistence.Repositories.CarPricingRepositories
{
    public class CarPricingRepository : ICarPricingRepository   // Repository interface'ini implemente ediyor
    {
        private readonly CarBookContext _context;               // Veritabanı bağlantısı için DbContext referansı

        public CarPricingRepository(CarBookContext context)
        {
            // Constructor → dependency injection ile gelen DbContext'i içerde kullanmak için alıyoruz
            _context = context;
        }

        // --------------------------------------------------------
        // 1) CarPricing tablosundaki fiyatları, araç ve marka bilgileriyle birlikte getirir
        // --------------------------------------------------------
        public List<CarPricing> GetCarsPricingWithCars()
        {
            // _context.CarPricings → CarPricing tablosuna erişiyoruz
            // Include(x => x.Car) → Fiyata bağlı olan Car bilgisini getirir
            // ThenInclude(y => y.Brand) → Car → Brand ilişkisini de dahil eder (yani JOIN JOIN)
            // Include(x => x.Pricing) → Fiyatın hangi pricing kategorisine ait olduğunu getirir (Ör: Günlük, Haftalık, Aylık)
            // Where(z => z.PricingID == 2) → Sadece PricingID’si 2 olan kayıtları filtreler
            // ToList() → Sorguyu veritabanına gönderir ve sonuçları liste olarak döner

            var values = _context.CarPricings
                                 .Include(x => x.Car)              // Car bilgisi dahil
                                 .ThenInclude(y => y.Brand)        // Car → Brand dahil
                                 .Include(x => x.Pricing)          // Pricing bilgisi dahil
                                 .Where(z => z.PricingID == 2)     // PricingID = 2 filtrele
                                 .ToList();                        // SQL sorgusunu çalıştır ve listeye dönüştür

            return values; // Verileri döndür
        }
        public List<CarPricing> GetCarPricingWithTimePeriod()
        {
            throw new NotImplementedException();
        }

        public List<CarPricingViewModel> GetCarPricingWithTimePeriod1()
        {
            List<CarPricingViewModel> values = new List<CarPricingViewModel>();
            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "Select * From (Select Model,Name,CoverImageUrl,PricingID,Amount From CarPricings Inner Join Cars On Cars.CarID=CarPricings.CarId Inner Join Brands On Brands.BrandID=Cars.BrandID) As SourceTable Pivot (Sum(Amount) For PricingID In ([2],[3],[4])) as PivotTable;";
                command.CommandType = System.Data.CommandType.Text;
                _context.Database.OpenConnection();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CarPricingViewModel carPricingViewModel = new CarPricingViewModel()
                        {
                            Brand = reader["Name"].ToString(),
                            Model = reader["Model"].ToString(),
                            CoverImageUrl = reader["CoverImageUrl"].ToString(),
                            Amounts = new List<decimal>
                            {
                                Convert.ToDecimal(reader["2"]),
                                Convert.ToDecimal(reader["3"]),
                                Convert.ToDecimal(reader["4"])
                            }
                        };
                        values.Add(carPricingViewModel);
                    }
                }
                _context.Database.CloseConnection();
                return values;
            }
        }
    }
}
