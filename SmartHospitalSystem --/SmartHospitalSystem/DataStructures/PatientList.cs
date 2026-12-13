using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class PatientList
    {
        public PatientNode Head { get; private set; }
        public PatientNode Tail { get; private set; }
        public int Count { get; private set; }

        public void AddLast(Patient patient)
        {
            var node = new PatientNode(patient);
            if (Head == null)
            {
                Head = Tail = node;
            }
            else
            {
                Tail.Next = node;
                node.Prev = Tail;
                Tail = node;
            }
            Count++;
        }

        public Patient FindById(string id)
        {
            PatientNode curr = Head;
            while (curr != null)
            {
                if (curr.Data.PatientId == id) return curr.Data;
                curr = curr.Next;
            }
            return null;
        }

        public int CountActiveCritical()
        {
            int count = 0;
            PatientNode curr = Head;
            while (curr != null)
            {
                if (!curr.Data.IsDischarged && curr.Data.Severity == SeverityLevel.Critical)
                    count++;
                curr = curr.Next;
            }
            return count;
        }
    }
}