using System;

namespace SmartHospitalSystem.Models
{
    public class MedicalAction
    {
        public int ActionId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string ActionType { get; set; }
        public string Details { get; set; }
        public DateTime Timestamp { get; set; }
        public MedicalAction Next { get; set; }

        public MedicalAction(int actionId, int patientId, string patientName, string actionType, string details)
        {
            ActionId = actionId;
            PatientId = patientId;
            PatientName = patientName;
            ActionType = actionType;
            Details = details;
            Timestamp = DateTime.Now;
            Next = null;
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss}] {ActionType} - {PatientName} (ID:{PatientId}): {Details}";
        }
    }
}