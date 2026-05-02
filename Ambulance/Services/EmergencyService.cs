using System;
using System.Collections.Generic;
using System.Linq;
using Ambulance.Models;
using AmbModel = Ambulance.Models.Ambulance;

namespace Ambulance.Services
{
    public class EmergencyService
    {
        private readonly List<EmergencyCase> _cases = new();
        private readonly List<AmbModel> _ambulances = new();

        public EmergencyService()
        {
            // İlkin ambulans nümunələri əlavə olunur.
            // Səbəb: Test və demo məqsədləri üçün bir neçə ambulansla başlamaq rahatdır.
            _ambulances.Add(new AmbModel("34-AMB-001", "Ali Veli"));
            _ambulances.Add(new AmbModel("34-AMB-002", "Ayse Demir"));
            _ambulances.Add(new AmbModel("34-AMB-003", "Mehmet Can"));
        }

        public EmergencyCase CreateEmergencyCase(Patient patient, Priority priority)
        {
            // Metod: Yeni çağırış yaratmaq
            // Səbəb: Xəstə və prioritet daxil edilən zaman yeni EmergencyCase obyekti yaradılmalı və saxlanılmalıdır.
            var emergencyCase = new EmergencyCase(patient, priority);
            _cases.Add(emergencyCase);
            return emergencyCase;
        }

        public void AddAmbulance(AmbModel ambulance)
        {
            if (ambulance == null) throw new ArgumentNullException(nameof(ambulance), "Ambulans null ola bilməz.");
            _ambulances.Add(ambulance);
        }

        public void AssignAmbulance(string caseNo)
        {
            var emergencyCase = GetCase(caseNo) ?? throw new InvalidOperationException("Çağırış tapılmadı.");
            if (emergencyCase.Status != EmergencyStatus.Created)
                throw new InvalidOperationException("Yalnız 'Created' statuslu çağırışlara ambulans təyin edilə bilər.");

            var ambulance = _ambulances.FirstOrDefault(a => a.IsAvailable);
            if (ambulance == null) throw new InvalidOperationException("Mövcud ambulans tapılmadı.");

            // Ambulansın mövcudluğunu burada dəyişdirmirik.
            // `EmergencyCase.AssignAmbulance` daxilində ambulans təyin edilərkən
            // `IsAvailable` false ediləcək — biznes qaydası budur.
            emergencyCase.AssignAmbulance(ambulance);
        }

        // Metod: Yola çıxışı işə salır.
        // Səbəb: Service layer-dən çağırışın statusunu OnRoute-ə keçirmək üçün lazım olan wrapper funksiyası.
        public void StartDispatch(string caseNo)
        {
            var emergencyCase = GetCase(caseNo) ?? throw new InvalidOperationException("Çağırış tapılmadı.");
            emergencyCase.StartDispatch();
        }

        // Metod: Çağırışı tamamlayır.
        // Səbəb: Çağırış bitdikdə statusu Completed-ə dəyişmək və ambulansı azad etmək üçün istifadə olunur.
        public void CompleteCase(string caseNo)
        {
            var emergencyCase = GetCase(caseNo) ?? throw new InvalidOperationException("Çağırış tapılmadı.");
            emergencyCase.CompleteCase();
        }

        public EmergencyCase? GetCase(string caseNo)
        {
            // Metod: CaseNo ilə çağırışı axtarır.
            // Səbəb: İstifadəçi və ya UI tərəfindən daxil edilən CaseNo-ya əsasən konkret çağırışı əldə etmək üçün lazımdır.
            if (string.IsNullOrWhiteSpace(caseNo)) return null;
            return _cases.FirstOrDefault(c => c.CaseNo.Equals(caseNo, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<EmergencyCase> GetAllCases()
        {
            // Metod: Bütün çağırışları döndürür.
            // Səbəb: Sistemdəki cari vəziyyəti görmək və hesabat üçün istifadə olunur.
            return _cases.AsReadOnly();
        }

        public IEnumerable<EmergencyCase> GetCasesByStatus(string status)
        {
            // Metod: Statusa görə çağırışları filtr edir.
            // Səbəb: İstifadəçi müəyyən bir statusdakı çağırışları görmək istəyə bilər.
            if (!Enum.TryParse<EmergencyStatus>(status, true, out var parsed))
                throw new ArgumentException("Yanlış status.", nameof(status));
            return _cases.Where(c => c.Status == parsed);
        }

        public IEnumerable<EmergencyCase> GetHighPriorityCases()
        {
            // Metod: Yüksək prioritetli çağırışları qaytarır.
            // Səbəb: Prioritetə görə təcili müdaxilə tələb olunan çağırışları ayrıca izləmək üçün lazımdır.
            return _cases.Where(c => c.Priority == Priority.High);
        }

        public IEnumerable<AmbModel> GetAvailableAmbulances()
        {
            // Metod: Mövcud ambulansları qaytarır.
            // Səbəb: Yeni təyinat üçün istifadə edilə bilən ambulansları göstərmək üçün lazımdır.
            return _ambulances.Where(a => a.IsAvailable);
        }

        // Xülasə metriklər: sistem statistikası üçün qısa xassələr
        public int TotalCases => _cases.Count;
        public int ActiveCases => _cases.Count(c => c.Status != EmergencyStatus.Completed);
        public int CompletedCases => _cases.Count(c => c.Status == EmergencyStatus.Completed);
        public int AvailableAmbulancesCount => _ambulances.Count(a => a.IsAvailable);
    }
}
