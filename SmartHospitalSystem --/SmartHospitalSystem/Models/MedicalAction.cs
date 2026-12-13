using System;

namespace SmartHospitalSystem.Models
{
    public enum ActionType
    {
        Admitted,
        MedicineDispensed,
        LabOrdered,
        Discharged
    }

    public class MedicalAction
    {
        public string ActionId { get; set; }
        public ActionType Type { get; set; }
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public string TargetCode { get; set; }
        public string TargetName { get; set; }
        public int Quantity { get; set; }
        public DateTime Timestamp { get; set; }
        public string Summary { get; set; }

        public MedicalAction(string actionId, ActionType type, string patId, string patName, string targetCode, string targetName, int qty, string summary)
        {
            ActionId = actionId;
            Type = type;
            PatientId = patId;
            PatientName = patName;
            TargetCode = targetCode;
            TargetName = targetName;
            Quantity = qty;
            Timestamp = DateTime.Now;
            Summary = summary;
        }

        public override string ToString() => $"[{Timestamp:HH:mm:ss}] {PatientName} ({PatientId}) — {Summary}";
    }
}