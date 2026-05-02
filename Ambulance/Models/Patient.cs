using System;
using Ambulance.Helpers;

namespace Ambulance.Models
{
    public class Patient
    {
        // X?st? modeli: Id avtomatik art?r, sah?l?r yaln?z constructor vasit?sil? t?yin olunur
        public int Id { get; private set; }
        public string FullName { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Location { get; private set; }

        public Patient(string fullName, string phoneNumber, string location)
        {
            // Konstruktor: yeni Patient obyekti yaradır.
            // Səbəb: məlumatları yoxlamaq və ID avtomatik təyin etmək üçün konstruktor istifadə olunur.
            // ValidationHelper vasitəsilə input yoxlanılır; səhv halında ArgumentException atılır.
            if (!ValidationHelper.CheckFullName(fullName))
                throw new ArgumentException("Tam ad ən azı ad və soyaddan ibarət olmalıdır.", nameof(fullName));
            if (!ValidationHelper.CheckPhoneNumber(phoneNumber))
                throw new ArgumentException("Telefon nömrəsi yalnız rəqəmlərdən ibarət olmalı və 10–15 simvol arası olmalıdır.", nameof(phoneNumber));
            if (!ValidationHelper.CheckLocation(location))
                throw new ArgumentException("Ünvan boş ola bilməz.", nameof(location));

            Id = ValidationHelper.GeneratePatientId();
            FullName = fullName.Trim();
            PhoneNumber = phoneNumber;
            Location = location.Trim();
        }
    }
}
