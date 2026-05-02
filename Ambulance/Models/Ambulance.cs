using System;
using Ambulance.Helpers;

namespace Ambulance.Models
{
    public class Ambulance
    {
        // Ambulans modeli: Id avtomatik artır, IsAvailable internal set ilə qorunur
        public int Id { get; private set; }
        public string PlateNumber { get; private set; }
        public string DriverName { get; private set; }
        public bool IsAvailable { get; internal set; } = true;

        public Ambulance(string plateNumber, string driverName)
        {
            // Konstruktor: yeni Ambulance obyekti yaradır.
            // Səbəb: Ambulansların məlumatlarını yaratmaq və avtomatik ID təyin etmək üçün konstruktor istifadə olunur.
            if (string.IsNullOrWhiteSpace(plateNumber))
                throw new ArgumentException("Plaka nömrəsi boş ola bilməz.", nameof(plateNumber));
            if (string.IsNullOrWhiteSpace(driverName))
                throw new ArgumentException("Sürücü adı boş ola bilməz.", nameof(driverName));

            Id = ValidationHelper.GenerateAmbulanceId();
            PlateNumber = plateNumber.Trim();
            DriverName = driverName.Trim();
        }
    }
}
