using System;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class TriageQueue
    {
        private Node head;
        public int Count { get; private set; }

        public TriageQueue()
        {
            head = null;
            Count = 0;

        }

        public void Enqueue(Patient p)
        {
            if (p == null)
                throw new ArgumentNullException(nameof(p), "Invalid patient data.");

            Node newNode = new Node(p);

            if (head == null || p.SeverityScore > head.Data.SeverityScore)
            {
                newNode.Next = head;
                head = newNode;
                Count++;
                return;
            }

            Node current = head;
            while (current.Next != null && current.Next.Data.SeverityScore >= p.SeverityScore)
            {
                current = current.Next;
            }

            newNode.Next = current.Next;
            current.Next = newNode;
            Count++;
        }

        public Patient Dequeue()
        {
            if (head == null)
                throw new InvalidOperationException("Emergency queue is empty.");

            Patient nextPatient = head.Data;
            head = head.Next;
            Count--;

            return nextPatient;
        }

        public Patient Peek()
        {
            if (head == null)
                throw new InvalidOperationException("Emergency queue is empty.");

            return head.Data;
        }

        public Patient[] GetAllPatients()
        {
            Patient[] list = new Patient[Count];
            Node current = head;
            int i = 0;

            while (current != null)
            {
                list[i] = current.Data;
                current = current.Next;
                i++;
            }

            return list;
        }
    }
}
