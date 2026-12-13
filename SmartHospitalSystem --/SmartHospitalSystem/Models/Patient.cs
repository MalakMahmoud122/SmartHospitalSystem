using System;

namespace SmartHospitalSystem.Models
{
    public enum SeverityLevel
    {
        Critical = 1,
        Urgent = 2,
        Normal = 3
    }

    public class DispensedMedicineNode
    {
        public string MedicineId { get; set; }
        public string MedicineName { get; set; }
        public int Quantity { get; set; }
        public DateTime DispensedAt { get; set; }
        public DispensedMedicineNode Next { get; set; }

        public DispensedMedicineNode(string id, string name, int qty, DateTime time)
        {
            MedicineId = id;
            MedicineName = name;
            Quantity = qty;
            DispensedAt = time;
        }
    }

    public class LabOrderNode
    {
        public string OrderId { get; set; }
        public string TestName { get; set; }
        public DateTime OrderedAt { get; set; }
        public LabOrderNode Next { get; set; }

        public LabOrderNode(string id, string test, DateTime time)
        {
            OrderId = id;
            TestName = test;
            OrderedAt = time;
        }
    }

    public class Patient
    {
        public string PatientId { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public SeverityLevel Severity { get; set; }
        public string AssignedRoomCode { get; set; }
        public RoomCategory RoomType { get; set; }
        public DateTime AdmissionTime { get; set; }
        public bool IsDischarged { get; set; }

        public DispensedMedicineNode MedicinesHead { get; set; }
        public LabOrderNode LabOrdersHead { get; set; }

        public Patient(string id, string name, int age, SeverityLevel severity, string roomCode, RoomCategory roomType, DateTime admissionTime)
        {
            PatientId = id;
            FullName = name;
            Age = age;
            Severity = severity;
            AssignedRoomCode = roomCode;
            RoomType = roomType;
            AdmissionTime = admissionTime;
            IsDischarged = false;
        }

        public void AddMedicine(string medId, string medName, int qty, DateTime time)
        {
            var node = new DispensedMedicineNode(medId, medName, qty, time) { Next = MedicinesHead };
            MedicinesHead = node;
        }

        public bool RemoveMedicine(string medId, int qty)
        {
            DispensedMedicineNode curr = MedicinesHead, prev = null;
            while (curr != null)
            {
                if (curr.MedicineId == medId && curr.Quantity == qty)
                {
                    if (prev == null) MedicinesHead = curr.Next;
                    else prev.Next = curr.Next;
                    return true;
                }
                prev = curr;
                curr = curr.Next;
            }
            return false;
        }

        public void AddLabOrder(string orderId, string testName, DateTime time)
        {
            var node = new LabOrderNode(orderId, testName, time) { Next = LabOrdersHead };
            LabOrdersHead = node;
        }

        public bool RemoveLabOrder(string orderId)
        {
            LabOrderNode curr = LabOrdersHead, prev = null;
            while (curr != null)
            {
                if (curr.OrderId == orderId)
                {
                    if (prev == null) LabOrdersHead = curr.Next;
                    else prev.Next = curr.Next;
                    return true;
                }
                prev = curr;
                curr = curr.Next;
            }
            return false;
        }

        public override string ToString() => $"{PatientId} - {FullName} ({AssignedRoomCode})";
    }
}
