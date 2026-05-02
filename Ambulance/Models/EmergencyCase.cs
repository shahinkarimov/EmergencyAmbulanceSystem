using System;
using Ambulance.Helpers;

namespace Ambulance.Models
{
    public class EmergencyCase
    {
        // Bu sinif təcili yardım halını təmsil edir.
        // Biznes qaydaları:
        // - Status yalnız internal metodlarla dəyişir: Created -> Assigned -> OnRoute -> Completed
        // - Ambulans bir dəfə təyin olunduqda onun `IsAvailable` dəyəri false edilməlidir ki, başqa case-a təyin olunmasın.
        // Şərhlər və yoxlamalar azərbaycanca verilmişdir.
        public string CaseNo { get; private set; }
        public Patient Patient { get; private set; }
        public Priority Priority { get; private set; }  
        public EmergencyStatus Status { get; private set; }
        public Ambulance? AssignedAmbulance { get; private set; }

        public EmergencyCase(Patient patient, Priority priority)
        {
            // Konstruktor: yeni EmergencyCase yaradır.
            // Səbəb: Patient və prioriteti saxlayan, unikal CaseNo təyin edən əsas modeldir.
            Patient = patient ?? throw new ArgumentNullException(nameof(patient));
            Priority = priority;
            CaseNo = ValidationHelper.GenerateCaseNo();
            Status = EmergencyStatus.Created;
        }

        internal void AssignAmbulance(Ambulance ambulance)
        {
            if (ambulance == null) throw new ArgumentNullException(nameof(ambulance));
            if (AssignedAmbulance != null) throw new InvalidOperationException("Bu çağırışa artıq ambulans təyin edilib.");
            if (!ambulance.IsAvailable) throw new InvalidOperationException("Ambulans mövcud deyil.");

            // Ambulans? bu case-? t?yin edirik v? d?rhal onun m�vcudlu?unu false edirik
            // bel?likl? eyni ambulans dig?r case ���n istifad? olunmayacaq.
            AssignedAmbulance = ambulance;
            ambulance.IsAvailable = false; // internal setter oldu?u ���n eyni assembly daxilind? icaz?lidir
            Status = EmergencyStatus.Assigned;
        }

        internal void StartDispatch()
        {
            // Metod: Yola �?x??? qeyd edir.
            // S?b?b: Ambulans?n s�r�c�s� departura �?xanda case statusunu OnRoute-a d?yi?m?liyik.
            if (Status != EmergencyStatus.Assigned) throw new InvalidOperationException("Yola �?x?? ���n �a??r?? ?vv?lc? t?yin edilmi? olmal?d?r.");
            if (AssignedAmbulance == null) throw new InvalidOperationException("He� bir ambulans t?yin edilm?yib.");

            Status = EmergencyStatus.OnRoute;
            AssignedAmbulance.IsAvailable = false;
        }

        internal void CompleteCase()
        {
            // Metod: Case-i tamamlayır.
            // Səbəb: Çağırış bitdikdə status Completed olmalı və ambulans yenidən mövcud olmalıdır.
            if (Status != EmergencyStatus.OnRoute) throw new InvalidOperationException("Tamamlamaq üçün çağırış yolda olmalıdır.");
            if (AssignedAmbulance == null) throw new InvalidOperationException("Heç bir ambulans təyin edilməyib.");

            Status = EmergencyStatus.Completed;
            AssignedAmbulance.IsAvailable = true;
        }
    }
}
