using System;
using Ambulance.Models;
using Ambulance.Services;

namespace Ambulance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Proqramın əsas döngüsü: menyu əsaslı istifadəçi interfeysi
            // Biznes qaydası: Status axını yalnız xidmət daxilində mümkün olacaq
            // Konsolda azərbaycan hərflərinin düzgün çıxışı üçün UTF-8 kodlamasını təyin edirik
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var service = new EmergencyService();
            while (true)
            {
                Console.WriteLine("\n--- Təcili Tibb Xidməti Dispetç Sistemi ---");
                Console.WriteLine("1. Yeni təcili yardım çağırışı yarat");
                Console.WriteLine("2. Ambulans təyin et");
                Console.WriteLine("3. Yola çıxmağı başlat");
                Console.WriteLine("4. Vəziyyəti tamamla");
                Console.WriteLine("5. CaseNo ilə çağırışı əldə et");
                Console.WriteLine("6. Bütün çağırışları göstər");
                Console.WriteLine("7. Statusa görə filtr");
                Console.WriteLine("8. Yüksək prioritetli çağırışlar");
                Console.WriteLine("9. Mövcud ambulanslar");
                Console.WriteLine("10. Sistem məlumatı");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçiminizi daxil edin: ");
                var input = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (input)
                    {
                        case "1":
                            CreateCase(service);
                            break;
                        case "2":
                            AssignAmbulance(service);
                            break;
                        case "3":
                            StartDispatch(service);
                            break;
                        case "4":
                            CompleteCase(service);
                            break;
                        case "5":
                            GetCase(service);
                            break;
                        case "6":
                            GetAllCases(service);
                            break;
                        case "7":
                            FilterByStatus(service);
                            break;
                        case "8":
                            ShowHighPriority(service);
                            break;
                        case "9":
                            ShowAvailableAmbulances(service);
                            break;
                        case "10":
                            ShowSystemInfo(service);
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Yanlış seçim.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                }
            }
        }

        static void CreateCase(EmergencyService service)
        {
            // Yeni emergency case yaradırıq. Validation `Patient` konstruktorunda edilir.
            Console.Write("Tam Ad: ");
            var name = Console.ReadLine() ?? string.Empty;
            Console.Write("Telefon Nömrəsi: ");
            var phone = Console.ReadLine() ?? string.Empty;
            Console.Write("Ünvan/Lokasiya: ");
            var location = Console.ReadLine() ?? string.Empty;
            Console.Write("Prioritet (Low/Medium/High): ");
            var priorityStr = Console.ReadLine() ?? "Low";

            if (!Enum.TryParse<Priority>(priorityStr, true, out var priority)) priority = Priority.Low;

            var patient = new Patient(name, phone, location);
            var emg = service.CreateEmergencyCase(patient, priority);
            Console.WriteLine($"Yaradıldı: {emg.CaseNo}");
        }

        static void AssignAmbulance(EmergencyService service)
        {
            // Metod: İstifadəçi tərəfindən CaseNo daxil edilərək ambulans təyini həyata keçirilir.
            // Səbəb: Konsol UI vasitəsilə service funksiyalarını çağırmaq üçün bu wrapper funksiyalar lazımdır.
            Console.Write("CaseNo: ");
            var caseNo = Console.ReadLine() ?? string.Empty;
            service.AssignAmbulance(caseNo);
            Console.WriteLine("Ambulans təyin olundu.");
        }

        static void StartDispatch(EmergencyService service)
        {
            Console.Write("CaseNo: ");
            var caseNo = Console.ReadLine() ?? string.Empty;
            service.StartDispatch(caseNo);
            Console.WriteLine("Yola çıxış başlatıldı.");
        }

        static void CompleteCase(EmergencyService service)
        {
            Console.Write("CaseNo: ");
            var caseNo = Console.ReadLine() ?? string.Empty;
            service.CompleteCase(caseNo);
            Console.WriteLine("Çağırış tamamlandı.");
        }

        static void GetCase(EmergencyService service)
        {
            Console.Write("CaseNo: ");
            var caseNo = Console.ReadLine() ?? string.Empty;
            var emg = service.GetCase(caseNo);
            if (emg == null) Console.WriteLine("Tapılmadı.");
            else PrintCase(emg);
        }

        static void GetAllCases(EmergencyService service)
        {
            var all = service.GetAllCases();
            foreach (var c in all)
            {
                PrintCase(c);
            }
        }

        static void FilterByStatus(EmergencyService service)
        {
            Console.Write("Status (Created/Assigned/OnRoute/Completed): ");
            var status = Console.ReadLine() ?? string.Empty;
            var list = service.GetCasesByStatus(status);
            foreach (var c in list) PrintCase(c);
        }

        static void ShowHighPriority(EmergencyService service)
        {
            var list = service.GetHighPriorityCases();
            foreach (var c in list) PrintCase(c);
        }

        static void ShowAvailableAmbulances(EmergencyService service)
        {
            var list = service.GetAvailableAmbulances();
            foreach (var a in list)
            {
                Console.WriteLine($"Id:{a.Id} Nömrə:{a.PlateNumber} Sürücü:{a.DriverName} Mövcuddur:{a.IsAvailable}");
            }
        }

        static void ShowSystemInfo(EmergencyService service)
        {
            Console.WriteLine($"Ümumi çağırışlar: {service.TotalCases}");
            Console.WriteLine($"Aktiv çağırışlar: {service.ActiveCases}");
            Console.WriteLine($"Tamamlanan çağırışlar: {service.CompletedCases}");
            Console.WriteLine($"Mövcud ambulanslar: {service.AvailableAmbulancesCount}");
        }

        static void PrintCase(EmergencyCase c)
        {
            Console.WriteLine($"Case:{c.CaseNo} Status:{c.Status} Prioritet:{c.Priority} Xəstə:{c.Patient.FullName} Telefon:{c.Patient.PhoneNumber} Ünvan:{c.Patient.Location} Ambulans:{c.AssignedAmbulance?.PlateNumber ?? "-"}");
        }
    }
}
