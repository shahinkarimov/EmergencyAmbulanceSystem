using System;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using System.Threading;

namespace Ambulance.Helpers
{
    internal static class ValidationHelper
    {
        private static int _patientIdCounter = 0;
        private static int _ambulanceIdCounter = 0;
        private static int _caseCounter = 1000; // to produce EMG1001 on first increment
        private static readonly ConcurrentDictionary<string, bool> _usedCaseNos = new();

        public static bool CheckFullName(string fullName)
        {
            // Tam adı yoxlayır: ən azı ad və soyad olmalıdır
            // Səbəb: Sadə validasiya qaydası olaraq istifadəçinin tam adı təmin edilməlidir.
            if (string.IsNullOrWhiteSpace(fullName)) return false;
            var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2;
        }

        public static bool CheckPhoneNumber(string phone)
        {
            // Telefon yalnız rəqəmlərdən ibarət olmalıdır və 10-15 simvol arası
            // Səbəb: Kontakt üçün standard formatın təmin edilməsi.
            if (string.IsNullOrWhiteSpace(phone)) return false;
            if (phone.Length < 10 || phone.Length > 15) return false;
            return Regex.IsMatch(phone, "^[0-9]+$");
        }

        public static bool CheckLocation(string location)
        {
            // Səbəb: Lokasiya boş olmamalıdır, çünki çağırış üçün ünvan vacibdir.
            return !string.IsNullOrWhiteSpace(location);
        }

        public static int GeneratePatientId()
        {
            // Metod: Yeni Patient Id yaradır.
            // Səbəb: Hər yeni xəstə üçün unikal və ardıcıl Id təmin etmək lazımdır.
            return Interlocked.Increment(ref _patientIdCounter);
        }

        public static int GenerateAmbulanceId()
        {
            // Metod: Yeni Ambulance Id yaradır.
            // Səbəb: Ambulanslara unikal Id təyin etmək üçün ardıcıl counter istifadə olunur.
            return Interlocked.Increment(ref _ambulanceIdCounter);
        }

        public static string GenerateCaseNo()
        {
            // Metod: Unikal CaseNo (EMGxxxx) yaradır.
            // Səbəb: Hər emergency case üçün unikal və oxunaqlı nömrə tələb olunur.
            while (true)
            {
                var next = Interlocked.Increment(ref _caseCounter);
                var caseNo = $"EMG{next}";
                if (_usedCaseNos.TryAdd(caseNo, true))
                {
                    return caseNo;
                }
                // else loop to generate another
            }
        }
    }
}
