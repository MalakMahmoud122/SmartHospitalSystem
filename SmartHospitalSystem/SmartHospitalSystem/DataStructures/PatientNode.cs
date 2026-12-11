using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class PatientNode
    {
        public Patient Data { get; set; }
        public PatientNode Next { get; set; }
        public PatientNode Prev { get; set; }

        public PatientNode(Patient patient)
        {
            Data = patient;
            Next = null;
            Prev = null;
        }
    }
}
