using System;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class PatientList
    {
        private PatientNode head;
        private PatientNode tail;
        private PatientNode current;

        public int Count { get; private set; }

        public PatientList()
        {
            head = null;
            tail = null;
            current = null;
            Count = 0;
        }

        public void AddLast(Patient p)
        {
            if (p == null) return;

            PatientNode newNode = new PatientNode(p);

            if (head == null)
            {
                head = tail = current = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }

            Count++;
        }

        public void AddPatient(Patient p) => AddLast(p);

        public Patient SearchById(int id)
        {
            PatientNode temp = head;
            while (temp != null)
            {
                if (temp.Data.Id == id)
                {
                    current = temp;
                    return temp.Data;
                }
                temp = temp.Next;
            }
            return null;
        }

        public bool DeleteById(int id)
        {
            PatientNode temp = head;
            while (temp != null)
            {
                if (temp.Data.Id == id)
                {
                    if (current == temp)
                    {
                        current = temp.Next ?? temp.Prev;
                    }

                    if (temp == head && temp == tail)
                    {
                        head = tail = current = null;
                    }
                    else if (temp == head)
                    {
                        head = head.Next;
                        head.Prev = null;
                    }
                    else if (temp == tail)
                    {
                        tail = tail.Prev;
                        tail.Next = null;
                    }
                    else
                    {
                        temp.Prev.Next = temp.Next;
                        temp.Next.Prev = temp.Prev;
                    }

                    Count--;
                    return true;
                }
                temp = temp.Next;
            }
            return false;
        }

        public bool DeletePatient(int id) => DeleteById(id);

        public Patient MoveNext()
        {
            if (current == null)
            {
                current = head;
                return current?.Data;
            }

            if (current.Next != null)
            {
                current = current.Next;
            }

            return current.Data;
        }

        public Patient MovePrevious()
        {
            if (current == null)
            {
                current = head;
                return current?.Data;
            }

            if (current.Prev != null)
            {
                current = current.Prev;
            }

            return current.Data;
        }

        public Patient GetCurrent()
        {
            return current?.Data;
        }

        public Patient[] GetAll()
        {
            Patient[] patients = new Patient[Count];
            PatientNode temp = head;
            int index = 0;

            while (temp != null)
            {
                patients[index] = temp.Data;
                temp = temp.Next;
                index++;
            }

            return patients;
        }
    }
}